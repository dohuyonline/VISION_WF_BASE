using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using SharpDX;
using SharpDX.D3DCompiler;
using SharpDX.Direct3D;
using SharpDX.Mathematics.Interop;
using D2D = SharpDX.Direct2D1;
using D3D = SharpDX.Direct3D11;
using DW = SharpDX.DirectWrite;
using DXGI = SharpDX.DXGI;
using Color = System.Drawing.Color;
using Rectangle = System.Drawing.Rectangle;
using RectangleF = System.Drawing.RectangleF;

namespace Drv.StepTimeline
{
    /// <summary>
    /// Window-owned GPU timeline renderer. The CPU uploads time intervals when data changes;
    /// the vertex shader computes screen coordinates on every view change.
    /// All methods, including disposal, must be called on the owning UI thread.
    /// </summary>
    internal sealed class cStepTimelineDxRenderer : IDisposable
    {
        internal struct Instance
        {
            public double StartMs;
            public double EndMs;
            public int Row;
            public Color Color;
            public float DurationMs;
            // 1: unknown end, 2: discontinuity notice, 4: overview aggregate.
            public uint Flags;
            public uint Id;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct GpuInstance
        {
            public float StartHigh, StartLow, EndHigh, EndLow;
            public float Row, Duration;
            public float Red, Green, Blue, Alpha;
            public uint Flags, Id;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ViewConstants
        {
            public float ViewHigh, ViewLow, PixelsPerMs, ViewSpan;
            public float PlotLeft, PlotTop, PlotWidth, PlotHeight;
            public float ClientWidth, ClientHeight, RowHeight, VerticalScroll;
            public float Threshold;
            public uint SelectedId;
            public float Reserved1, Reserved2;
        }

        internal sealed class Batch : IDisposable
        {
            private cStepTimelineDxRenderer mOwner;
            internal D3D.Buffer Buffer;
            internal int Count;
            internal bool IsDisposed { get { return mOwner == null; } }

            internal Batch(cStepTimelineDxRenderer owner, D3D.Buffer buffer, int count)
            {
                mOwner = owner;
                Buffer = buffer;
                Count = count;
            }

            public void Dispose()
            {
                if (mOwner == null) return;
                var owner = mOwner;
                mOwner = null;
                Buffer?.Dispose();
                Buffer = null;
                Count = 0;
                owner.mBatches.Remove(this);
            }

            internal bool BelongsTo(cStepTimelineDxRenderer renderer)
            {
                return ReferenceEquals(mOwner, renderer);
            }
        }

        private readonly HashSet<Batch> mBatches = new HashSet<Batch>();
        private readonly Dictionary<int, DW.TextFormat> mTextFormats = new Dictionary<int, DW.TextFormat>();
        private D3D.Device mDevice;
        private D3D.DeviceContext mContext;
        private DXGI.SwapChain mSwapChain;
        private D3D.Texture2D mBackBuffer;
        private D3D.RenderTargetView mRenderView;
        private D2D.Factory1 mD2dFactory;
        private D2D.Device mD2dDevice;
        private D2D.DeviceContext mOverlay;
        private D2D.Bitmap1 mOverlayTarget;
        private D2D.SolidColorBrush mOverlayBrush;
        private DW.Factory mWriteFactory;
        private D3D.VertexShader mVertexShader;
        private D3D.PixelShader mPixelShader;
        private D3D.InputLayout mInputLayout;
        private D3D.Buffer mConstants;
        private D3D.RasterizerState mRasterizer;
        private D3D.DepthStencilState mDepthState;
        private Size mSize;
        private bool mDisposed;
        private bool mOverlayActive;
        private int mClipDepth;
        private static readonly int InstanceStride = Utilities.SizeOf<GpuInstance>();

        public bool IsHardwareAccelerated { get; private set; }
        public bool IsDeviceLost { get; private set; }

        public cStepTimelineDxRenderer(IntPtr hwnd, Size size)
        {
            if (hwnd == IntPtr.Zero) throw new ArgumentException("렌더링 창이 없습니다.", nameof(hwnd));
            mSize = new Size(Math.Max(1, size.Width), Math.Max(1, size.Height));
            try
            {
                CreateDevice(hwnd);
                CreatePipeline();
                mD2dFactory = new D2D.Factory1(D2D.FactoryType.SingleThreaded);
                using (var dxgiDevice = mDevice.QueryInterface<DXGI.Device>())
                    mD2dDevice = new D2D.Device(mD2dFactory, dxgiDevice);
                mOverlay = new D2D.DeviceContext(mD2dDevice, D2D.DeviceContextOptions.None);
                mOverlay.AntialiasMode = D2D.AntialiasMode.Aliased;
                mOverlay.TextAntialiasMode = D2D.TextAntialiasMode.Grayscale;
                mWriteFactory = new DW.Factory();
                mOverlayBrush = new D2D.SolidColorBrush(mOverlay, new RawColor4(0, 0, 0, 1));
                CreateSizeResources();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void CreateDevice(IntPtr hwnd)
        {
            var description = new DXGI.SwapChainDescription
            {
                BufferCount = 2,
                ModeDescription = new DXGI.ModeDescription(mSize.Width, mSize.Height,
                    new DXGI.Rational(0, 1), DXGI.Format.B8G8R8A8_UNorm),
                IsWindowed = true,
                OutputHandle = hwnd,
                SampleDescription = new DXGI.SampleDescription(1, 0),
                SwapEffect = DXGI.SwapEffect.Discard,
                Usage = DXGI.Usage.RenderTargetOutput,
                Flags = DXGI.SwapChainFlags.None
            };
            var levels = new[] { FeatureLevel.Level_11_0 };
            try
            {
                D3D.Device.CreateWithSwapChain(DriverType.Hardware, D3D.DeviceCreationFlags.BgraSupport,
                    levels, description, out mDevice, out mSwapChain);
                IsHardwareAccelerated = true;
            }
            catch (SharpDXException)
            {
                mSwapChain?.Dispose();
                mSwapChain = null;
                mDevice?.Dispose();
                mDevice = null;
                // The caller displays this mode; software rendering is never reported as GPU acceleration.
                D3D.Device.CreateWithSwapChain(DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport,
                    levels, description, out mDevice, out mSwapChain);
                IsHardwareAccelerated = false;
            }
            mContext = mDevice.ImmediateContext;
            using (var factory = mSwapChain.GetParent<DXGI.Factory>())
                factory.MakeWindowAssociation(hwnd, DXGI.WindowAssociationFlags.IgnoreAll);
        }

        private void CreatePipeline()
        {
            using (var vertex = ShaderBytecode.Compile(ShaderSource, "VSMain", "vs_5_0", ShaderFlags.OptimizationLevel3))
            using (var pixel = ShaderBytecode.Compile(ShaderSource, "PSMain", "ps_5_0", ShaderFlags.OptimizationLevel3))
            {
                mVertexShader = new D3D.VertexShader(mDevice, vertex);
                mPixelShader = new D3D.PixelShader(mDevice, pixel);
                mInputLayout = new D3D.InputLayout(mDevice, vertex, new[]
                {
                    new D3D.InputElement("TIMES", 0, DXGI.Format.R32G32B32A32_Float, 0, 0,
                        D3D.InputClassification.PerInstanceData, 1),
                    new D3D.InputElement("META", 0, DXGI.Format.R32G32_Float, 16, 0,
                        D3D.InputClassification.PerInstanceData, 1),
                    new D3D.InputElement("COLOR", 0, DXGI.Format.R32G32B32A32_Float, 24, 0,
                        D3D.InputClassification.PerInstanceData, 1),
                    new D3D.InputElement("TAG", 0, DXGI.Format.R32G32_UInt, 40, 0,
                        D3D.InputClassification.PerInstanceData, 1)
                });
            }
            mConstants = new D3D.Buffer(mDevice, Utilities.SizeOf<ViewConstants>(), D3D.ResourceUsage.Default,
                D3D.BindFlags.ConstantBuffer, D3D.CpuAccessFlags.None, D3D.ResourceOptionFlags.None, 0);
            var rasterizer = D3D.RasterizerStateDescription.Default();
            rasterizer.CullMode = D3D.CullMode.None;
            rasterizer.FillMode = D3D.FillMode.Solid;
            rasterizer.IsScissorEnabled = true;
            rasterizer.IsDepthClipEnabled = true;
            mRasterizer = new D3D.RasterizerState(mDevice, rasterizer);
            mDepthState = new D3D.DepthStencilState(mDevice, new D3D.DepthStencilStateDescription
            {
                IsDepthEnabled = false,
                IsStencilEnabled = false,
                DepthWriteMask = D3D.DepthWriteMask.Zero,
                DepthComparison = D3D.Comparison.Always
            });
        }

        public Batch CreateBatch(Instance[] instances)
        {
            ThrowIfDisposed();
            if (instances == null) throw new ArgumentNullException(nameof(instances));
            D3D.Buffer buffer = null;
            if (instances.Length > 0)
            {
                var gpu = new GpuInstance[instances.Length];
                for (int i = 0; i < instances.Length; i++)
                {
                    var value = instances[i];
                    float startHigh = (float)value.StartMs;
                    float endHigh = (float)value.EndMs;
                    gpu[i] = new GpuInstance
                    {
                        StartHigh = startHigh,
                        StartLow = (float)(value.StartMs - startHigh),
                        EndHigh = endHigh,
                        EndLow = (float)(value.EndMs - endHigh),
                        Row = value.Row,
                        Duration = value.DurationMs,
                        Red = value.Color.R / 255f,
                        Green = value.Color.G / 255f,
                        Blue = value.Color.B / 255f,
                        Alpha = value.Color.A / 255f,
                        Flags = value.Flags,
                        Id = value.Id
                    };
                }
                buffer = D3D.Buffer.Create(mDevice, gpu, new D3D.BufferDescription
                {
                    SizeInBytes = checked(InstanceStride * gpu.Length),
                    Usage = D3D.ResourceUsage.Immutable,
                    BindFlags = D3D.BindFlags.VertexBuffer,
                    CpuAccessFlags = D3D.CpuAccessFlags.None,
                    OptionFlags = D3D.ResourceOptionFlags.None,
                    StructureByteStride = 0
                });
            }
            var batch = new Batch(this, buffer, instances.Length);
            mBatches.Add(batch);
            return batch;
        }

        public void Render(Size client, Rectangle plot, double viewStartMs, double viewSpanMs,
            float rowHeight, float verticalScroll, float thresholdMs, uint selectedId, IEnumerable<Batch> batches,
            Action<cStepTimelineDxRenderer> paintBackground, Action<cStepTimelineDxRenderer> paintForeground)
        {
            ThrowIfDisposed();
            if (client.Width <= 0 || client.Height <= 0) return;
            try
            {
                Resize(client);
                mContext.OutputMerger.SetTargets(mRenderView);
                mContext.ClearRenderTargetView(mRenderView, new RawColor4(1, 1, 1, 1));
                DrawOverlay(paintBackground);
                if (plot.Width > 0 && plot.Height > 0 && viewSpanMs > 0)
                    DrawBatches(plot, viewStartMs, viewSpanMs, rowHeight, verticalScroll,
                        thresholdMs, selectedId, batches);
                DrawOverlay(paintForeground);
                // Input is coalesced by the control; do not block its UI thread waiting for a vertical blank.
                mSwapChain.Present(0, DXGI.PresentFlags.None);
            }
            catch (SharpDXException)
            {
                IsDeviceLost = true;
                Dispose();
                throw;
            }
        }

        /// <summary>
        /// Draws an entire DX-only toolbar, detail panel, or empty-state surface without graph batches.
        /// Uses the same resize, clear, Direct2D draw scope, presentation and device-loss path as the chart.
        /// </summary>
        public void RenderOverlay(Size size, Action<cStepTimelineDxRenderer> draw)
        {
            Render(size, Rectangle.Empty, 0, 0, 0, 0, 0, 0, null, draw, null);
        }

        private void DrawBatches(Rectangle plot, double viewStartMs, double viewSpanMs,
            float rowHeight, float verticalScroll, float thresholdMs, uint selectedId, IEnumerable<Batch> batches)
        {
            float high = (float)viewStartMs;
            var constants = new ViewConstants
            {
                ViewHigh = high,
                ViewLow = (float)(viewStartMs - high),
                PixelsPerMs = (float)(plot.Width / viewSpanMs),
                ViewSpan = (float)viewSpanMs,
                PlotLeft = plot.Left,
                PlotTop = plot.Top,
                PlotWidth = plot.Width,
                PlotHeight = plot.Height,
                ClientWidth = mSize.Width,
                ClientHeight = mSize.Height,
                RowHeight = rowHeight,
                VerticalScroll = verticalScroll,
                Threshold = thresholdMs,
                SelectedId = selectedId
            };
            mContext.UpdateSubresource(ref constants, mConstants);
            mContext.OutputMerger.SetTargets(mRenderView);
            mContext.OutputMerger.SetBlendState(null);
            mContext.OutputMerger.SetDepthStencilState(mDepthState);
            mContext.Rasterizer.State = mRasterizer;
            mContext.Rasterizer.SetViewport(0, 0, mSize.Width, mSize.Height);
            mContext.Rasterizer.SetScissorRectangle(Math.Max(0, plot.Left), Math.Max(0, plot.Top),
                Math.Min(mSize.Width, plot.Right), Math.Min(mSize.Height, plot.Bottom));
            mContext.InputAssembler.InputLayout = mInputLayout;
            mContext.InputAssembler.PrimitiveTopology = PrimitiveTopology.TriangleStrip;
            mContext.VertexShader.Set(mVertexShader);
            mContext.VertexShader.SetConstantBuffer(0, mConstants);
            mContext.PixelShader.Set(mPixelShader);
            mContext.PixelShader.SetConstantBuffer(0, mConstants);
            mContext.GeometryShader.Set(null);
            mContext.HullShader.Set(null);
            mContext.DomainShader.Set(null);
            if (batches == null) return;
            foreach (Batch batch in batches)
            {
                if (batch == null || batch.Count == 0) continue;
                if (!batch.BelongsTo(this)) throw new InvalidOperationException("다른 렌더링 장치의 타임라인 자료입니다.");
                mContext.InputAssembler.SetVertexBuffers(0, new D3D.VertexBufferBinding(batch.Buffer, InstanceStride, 0));
                mContext.DrawInstanced(4, batch.Count, 0, 0);
            }
        }

        private void DrawOverlay(Action<cStepTimelineDxRenderer> draw)
        {
            if (draw == null) return;
            mContext.OutputMerger.SetTargets((D3D.RenderTargetView)null);
            mOverlay.BeginDraw();
            mOverlayActive = true;
            try { draw(this); }
            finally
            {
                while (mClipDepth > 0) { mOverlay.PopAxisAlignedClip(); mClipDepth--; }
                mOverlayActive = false;
                mOverlay.EndDraw();
            }
        }

        public void FillRectangle(RectangleF bounds, Color color)
        {
            RequireOverlay();
            SetBrush(color);
            mOverlay.FillRectangle(ToRaw(bounds), mOverlayBrush);
        }

        public void DrawRectangle(RectangleF bounds, Color color, float width = 1)
        {
            RequireOverlay();
            SetBrush(color);
            mOverlay.DrawRectangle(ToRaw(bounds), mOverlayBrush, width);
        }

        public void DrawLine(PointF start, PointF end, Color color, float width = 1)
        {
            RequireOverlay();
            SetBrush(color);
            mOverlay.DrawLine(new RawVector2(start.X, start.Y), new RawVector2(end.X, end.Y), mOverlayBrush, width);
        }

        public void DrawText(string text, RectangleF bounds, Color color, float fontPixels, bool centered = false)
        {
            DrawTextCore(text, bounds, color, fontPixels, centered, false);
        }

        /// <summary>Preserves explicit line breaks, wraps long lines, and clips text to the supplied panel bounds.</summary>
        public void DrawMultilineText(string text, RectangleF bounds, Color color, float fontPixels)
        {
            DrawTextCore(text, bounds, color, fontPixels, false, true);
        }

        private void DrawTextCore(string text, RectangleF bounds, Color color, float fontPixels, bool centered, bool wrap)
        {
            RequireOverlay();
            if (string.IsNullOrEmpty(text) || bounds.Width <= 0 || bounds.Height <= 0) return;
            int size = Math.Max(64, Math.Min(8192, (int)Math.Round(fontPixels * 64)));
            int key = size * 4 + (centered ? 1 : 0) + (wrap ? 2 : 0);
            DW.TextFormat format;
            if (!mTextFormats.TryGetValue(key, out format))
            {
                format = new DW.TextFormat(mWriteFactory, "맑은 고딕", size / 64f)
                {
                    TextAlignment = centered ? DW.TextAlignment.Center : DW.TextAlignment.Leading,
                    ParagraphAlignment = wrap ? DW.ParagraphAlignment.Near : DW.ParagraphAlignment.Center,
                    WordWrapping = wrap ? DW.WordWrapping.Wrap : DW.WordWrapping.NoWrap
                };
                mTextFormats.Add(key, format);
            }
            SetBrush(color);
            mOverlay.DrawText(text, format, ToRaw(bounds), mOverlayBrush, D2D.DrawTextOptions.Clip);
        }

        public void PushClip(RectangleF bounds)
        {
            RequireOverlay();
            mOverlay.PushAxisAlignedClip(ToRaw(bounds), D2D.AntialiasMode.Aliased);
            mClipDepth++;
        }

        public void PopClip()
        {
            RequireOverlay();
            if (mClipDepth <= 0) return;
            mOverlay.PopAxisAlignedClip();
            mClipDepth--;
        }

        private static RawRectangleF ToRaw(RectangleF rect)
        {
            return new RawRectangleF(rect.Left, rect.Top, rect.Right, rect.Bottom);
        }

        private void SetBrush(Color color)
        {
            mOverlayBrush.Color = new RawColor4(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
        }

        private void RequireOverlay()
        {
            ThrowIfDisposed();
            if (!mOverlayActive) throw new InvalidOperationException("DX 보조 표시는 그리기 콜백 안에서만 사용할 수 있습니다.");
        }

        private void Resize(Size size)
        {
            if (mSize == size) return;
            ReleaseSizeResources();
            mSwapChain.ResizeBuffers(2, size.Width, size.Height, DXGI.Format.B8G8R8A8_UNorm, DXGI.SwapChainFlags.None);
            mSize = size;
            CreateSizeResources();
        }

        private void CreateSizeResources()
        {
            mBackBuffer = D3D.Texture2D.FromSwapChain<D3D.Texture2D>(mSwapChain, 0);
            mRenderView = new D3D.RenderTargetView(mDevice, mBackBuffer);
            using (var surface = mBackBuffer.QueryInterface<DXGI.Surface>())
                mOverlayTarget = new D2D.Bitmap1(mOverlay, surface, new D2D.BitmapProperties1(
                    new D2D.PixelFormat(DXGI.Format.B8G8R8A8_UNorm, D2D.AlphaMode.Ignore),
                    96, 96, D2D.BitmapOptions.Target | D2D.BitmapOptions.CannotDraw));
            mOverlay.Target = mOverlayTarget;
        }

        private void ReleaseSizeResources()
        {
            if (mOverlay != null) mOverlay.Target = null;
            mContext?.ClearState();
            mContext?.Flush();
            mOverlayTarget?.Dispose();
            mOverlayTarget = null;
            mRenderView?.Dispose();
            mRenderView = null;
            mBackBuffer?.Dispose();
            mBackBuffer = null;
        }

        private void ThrowIfDisposed()
        {
            if (mDisposed) throw new ObjectDisposedException(nameof(cStepTimelineDxRenderer));
        }

        public void Dispose()
        {
            if (mDisposed) return;
            mDisposed = true;
            var batches = new Batch[mBatches.Count];
            mBatches.CopyTo(batches);
            foreach (Batch batch in batches) batch.Dispose();
            ReleaseSizeResources();
            foreach (var format in mTextFormats.Values) format.Dispose();
            mTextFormats.Clear();
            mOverlayBrush?.Dispose();
            mOverlayBrush = null;
            mOverlay?.Dispose();
            mOverlay = null;
            mD2dDevice?.Dispose();
            mD2dDevice = null;
            mD2dFactory?.Dispose();
            mD2dFactory = null;
            mWriteFactory?.Dispose();
            mWriteFactory = null;
            mDepthState?.Dispose();
            mDepthState = null;
            mRasterizer?.Dispose();
            mRasterizer = null;
            mConstants?.Dispose();
            mConstants = null;
            mInputLayout?.Dispose();
            mInputLayout = null;
            mPixelShader?.Dispose();
            mPixelShader = null;
            mVertexShader?.Dispose();
            mVertexShader = null;
            mSwapChain?.Dispose();
            mSwapChain = null;
            mContext?.Dispose();
            mContext = null;
            mDevice?.Dispose();
            mDevice = null;
        }

        // High/low time pairs preserve sub-ms detail without requiring shader double support.
        // 'precise' prevents re-association from cancelling the residual component during optimization.
        private const string ShaderSource = @"
cbuffer ViewConstants : register(b0)
{
    float4 View;
    float4 Plot;
    float4 Layout;
    float Threshold;
    uint SelectedId;
    float2 Reserved;
};
struct InstanceInput
{
    float4 Times : TIMES;
    float2 Meta : META;
    float4 Color : COLOR;
    uint2 Tag : TAG;
};
struct VertexOutput
{
    float4 Position : SV_POSITION;
    float2 Local : TEXCOORD0;
    nointerpolation float2 Size : TEXCOORD1;
    nointerpolation float4 Color : COLOR;
    nointerpolation uint2 Tag : TEXCOORD2;
    nointerpolation float Duration : TEXCOORD3;
};
VertexOutput VSMain(InstanceInput input, uint vertexId : SV_VertexID)
{
    VertexOutput output;
    precise float start = (input.Times.x - View.x) + (input.Times.y - View.y);
    precise float end = (input.Times.z - View.x) + (input.Times.w - View.y);
    bool openEnd = (input.Tag.x & 1u) != 0u;
    float left = start * View.z + Plot.x;
    float right = end * View.z + Plot.x;
    float top = Plot.y + input.Meta.x * Layout.z - Layout.w + 4.0;
    float height = max(8.0, Layout.z - 8.0);
    bool outside = right < Plot.x || left > Plot.x + Plot.z ||
                   top + height < Plot.y || top > Plot.y + Plot.w;
    // Clip before constructing triangles so extremely long intervals cannot produce huge coordinates.
    left = clamp(left, Plot.x, Plot.x + Plot.z);
    right = clamp(right, Plot.x, Plot.x + Plot.z);
    if (openEnd) { left -= 5.0; right = left + 10.0; }
    else right = max(right, left + 1.0);
    float2 size = float2(right - left, height);
    float2 corner = float2(vertexId & 1u, (vertexId >> 1u) & 1u);
    float2 pixel = float2(left, top) + corner * size;
    output.Position = outside ? float4(2, 2, 0, 1) :
        float4(pixel.x / Layout.x * 2.0 - 1.0, 1.0 - pixel.y / Layout.y * 2.0, 0, 1);
    output.Local = corner * size;
    output.Size = size;
    output.Color = input.Color;
    output.Tag = input.Tag;
    output.Duration = input.Meta.y;
    return output;
}
float4 PSMain(VertexOutput input) : SV_TARGET
{
    float2 p = input.Local;
    float2 edge = min(p, input.Size - p);
    bool selected = SelectedId != 0u && input.Tag.y == SelectedId;
    if ((input.Tag.x & 1u) != 0u)
    {
        float center = input.Size.x * 0.5;
        bool diamond = abs(p.x - center) + abs(p.y - 6.0) <= 5.0;
        bool stem = abs(p.x - center) <= 0.8 && p.y >= 12.0 && fmod(floor(p.y / 3.0), 2.0) == 0.0;
        if (!diamond && !stem) discard;
        return selected ? float4(0.12, 0.25, 0.86, 1) : float4(0.75, 0.21, 0.25, 1);
    }
    if (selected && min(edge.x, edge.y) < 2.0) return float4(0.12, 0.25, 0.86, 1);
    if ((input.Tag.x & 2u) != 0u && min(edge.x, edge.y) < 1.5 &&
        fmod(floor((p.x + p.y) / 4.0), 2.0) == 0.0) return float4(0.75, 0.21, 0.25, 1);
    if (input.Duration >= Threshold && p.y < 3.0) return float4(1, 0.65, 0, 1);
    return input.Color;
}";
    }
}
