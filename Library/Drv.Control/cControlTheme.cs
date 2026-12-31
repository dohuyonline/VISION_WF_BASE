using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using FormsControl = System.Windows.Forms.Control;

namespace Drv.Control
{
    public sealed class cControlPalette
    {
        public Color Menu { get; set; } = Color.FromArgb(23, 27, 30);
        public Color BackGround { get; set; } = Color.FromArgb(36, 43, 48);
        public Color Accent { get; set; } = Color.FromArgb(45, 212, 191);
        public Color Text { get; set; } = Color.FromArgb(241, 245, 246);
        public Color Border { get; set; } = Color.FromArgb(72, 84, 92);
        public Color PopupBorder { get; set; } = Color.FromArgb(133, 151, 163);
        public Color InputBackGround { get; set; } = Color.FromArgb(18, 23, 27);
        public Color InputText { get; set; } = Color.FromArgb(241, 245, 246);
        public Color Button { get; set; } = Color.FromArgb(49, 61, 68);
        public Color ButtonHover { get; set; } = Color.FromArgb(65, 85, 92);
        public Color HoverText { get; set; } = Color.FromArgb(252, 211, 77);
        public Color SelectedBackGround { get; set; } = Color.FromArgb(45, 212, 191);
        public Color SelectedText { get; set; } = Color.FromArgb(12, 34, 31);
        public Color DisabledText { get; set; } = Color.FromArgb(137, 151, 160);
        public Color Success { get; set; } = Color.FromArgb(74, 222, 128);
        public Color Warning { get; set; } = Color.FromArgb(251, 191, 36);
        public Color Error { get; set; } = Color.FromArgb(248, 113, 113);
    }

    public enum eControlThemeRole
    {
        Automatic, Surface, Menu, Input, Button, Success, Warning, Error, Preserve, Accent
    }

    public interface IControlThemeAware
    {
        void ApplyTheme(cControlPalette palette);
    }

    /// <summary>Runtime styling shared by the application and library dialogs.</summary>
    public static class cControlTheme
    {
        private sealed class ControlState
        {
            public ControlState() { }
            public bool Applied;
            public bool Pending;
            public bool Hover;
            public bool Excluded;
            public bool Input;
            public bool? Selected;
            public eControlThemeRole Role;
            public Color OriginalBack;
            public Color OriginalFore;
            public cControlPalette BackPalette;
            public cControlPalette ForePalette;
            public cControlPalette LastPalette;
            public Color LastBack;
            public Color LastFore;
            public int Version;
        }

        private static readonly ConditionalWeakTable<FormsControl, ControlState> States =
            new ConditionalWeakTable<FormsControl, ControlState>();
        private static readonly object RegistryLock = new object();
        private static readonly List<WeakReference<FormsControl>> ManagedControls = new List<WeakReference<FormsControl>>();
        private static readonly List<cControlPalette> KnownPalettes = new List<cControlPalette>();
        private static int mVersion;

        public static cControlPalette Current { get; private set; } = new cControlPalette();
        public static bool Enabled { get; private set; }

        // Initialize at startup or replace the palette while the application runs.
        public static void Initialize(cControlPalette palette)
        {
            if (palette == null) throw new ArgumentNullException(nameof(palette));
            lock (RegistryLock)
            {
                if (!KnownPalettes.Contains(Current)) KnownPalettes.Add(Current);
                if (!KnownPalettes.Contains(palette)) KnownPalettes.Add(palette);
                Current = palette;
                mVersion++;
            }
            Enabled = true;
            RefreshManagedControls();
        }

        private static void RefreshManagedControls()
        {
            var roots = new HashSet<FormsControl>();
            lock (RegistryLock)
            {
                for (int i = ManagedControls.Count - 1; i >= 0; i--)
                {
                    if (!ManagedControls[i].TryGetTarget(out var control) || control.IsDisposed)
                    {
                        ManagedControls.RemoveAt(i);
                        continue;
                    }
                    while (control.Parent != null) control = control.Parent;
                    roots.Add(control);
                }
            }
            foreach (var root in roots)
            {
                if (root.IsDisposed || root.Disposing) continue;
                if (root.InvokeRequired)
                {
                    try { root.BeginInvoke(new MethodInvoker(() => Apply(root))); }
                    catch (InvalidOperationException) { /* The window was closed during the change. */ }
                }
                else Apply(root);
            }
        }

        public static void SetRole(FormsControl control, eControlThemeRole role)
        {
            if (control == null) return;
            var state = States.GetOrCreateValue(control);
            state.Role = role;
            if (role == eControlThemeRole.Input) state.Input = true;
            if (state.Applied && Enabled) PaintControl(control, state);
        }

        public static void SetSelected(FormsControl control, bool selected, bool includeChildren = false)
        {
            if (control == null || control.IsDisposed) return;
            var state = States.GetOrCreateValue(control);
            state.Selected = selected;
            if (state.Applied && Enabled) PaintControl(control, state);
            if (includeChildren)
                foreach (FormsControl child in control.Controls)
                    SetSelected(child, selected, true);
        }

        public static bool IsSelected(FormsControl control)
        {
            return control != null && States.TryGetValue(control, out var state) && state.Selected == true;
        }

        public static void Exclude(FormsControl control)
        {
            if (control != null) States.GetOrCreateValue(control).Excluded = true;
        }

        public static bool IsManaged(FormsControl control)
        {
            return Enabled && control != null && States.TryGetValue(control, out var state) && state.Applied;
        }

        public static void Apply(FormsControl control)
        {
            if (!Enabled || control == null || control.IsDisposed || control.Disposing || IsDesignTime(control)) return;
            // Hidden embedded forms/controls must finish their own Load handlers
            // before the parent's traversal can style them.
            if (control is cThemedForm form && !form.ThemeReady) return;
            if (control is cThemedUserControl user && !user.ThemeReady) return;
            var state = States.GetOrCreateValue(control);
            if (state.Excluded || IsDrawingSurface(control))
            {
                if (state.Version != mVersion && control is IControlThemeAware excluded)
                {
                    state.Version = mVersion;
                    excluded.ApplyTheme(Current);
                }
                return;
            }
            bool firstApply = !state.Applied;
            bool changed = firstApply || state.Version != mVersion;
            if (firstApply)
            {
                state.OriginalBack = control.BackColor;
                state.OriginalFore = control.ForeColor;
                state.BackPalette = state.ForePalette = Current;
                state.Applied = true;
                lock (RegistryLock) ManagedControls.Add(new WeakReference<FormsControl>(control));
                control.ControlAdded += ChildAdded;
                control.EnabledChanged += AppearanceChanged;
                control.MouseEnter += MouseEntered;
                control.MouseLeave += MouseLeft;
                if (control is CheckBox check) check.CheckedChanged += AppearanceChanged;
                if (control is RadioButton radio) radio.CheckedChanged += AppearanceChanged;
            }
            else if (changed)
            {
                // Keep state colors assigned by the application after the last draw.
                if (control.BackColor != state.LastBack)
                {
                    state.OriginalBack = control.BackColor;
                    state.BackPalette = state.LastPalette;
                }
                if (control.ForeColor != state.LastFore)
                {
                    state.OriginalFore = control.ForeColor;
                    state.ForePalette = state.LastPalette;
                }
            }
            if (changed)
            {
                state.Version = mVersion;
                PaintControl(control, state);
                ApplySpecialControl(control, firstApply);
            }

            // Native input controls own their internal edit windows. The rounded tab
            // owns its header buttons; its public pages are styled separately.
            if (control is cCtrRoundedTabControl tabs)
            {
                foreach (var page in tabs.TabPages) Apply(page);
            }
            else if (!(control is TextBoxBase) && !(control is ComboBox) &&
                     !(control is UpDownBase) && !(control is DataGridView))
            {
                foreach (FormsControl child in control.Controls) Apply(child);
            }
            if (control.ContextMenuStrip != null) Apply(control.ContextMenuStrip);
            if (changed && control is IControlThemeAware aware) aware.ApplyTheme(Current);
        }

        private static bool IsDesignTime(FormsControl control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            for (var parent = control; parent != null; parent = parent.Parent)
                if (parent.Site != null && parent.Site.DesignMode) return true;
            return false;
        }

        private static bool IsDrawingSurface(FormsControl control)
        {
            string name = control.GetType().FullName ?? "";
            // Image pixels, inspection overlays, flow charts and timeline tracks have
            // their own semantic colors; only their surrounding UI is themed.
            return name.StartsWith("Cognex.", StringComparison.Ordinal) ||
                   name.StartsWith("ImageDisplayPlus.", StringComparison.Ordinal) ||
                   name.StartsWith("ICSharpCode.", StringComparison.Ordinal) ||
                   name == "Drv.Control.cCtrImageDisplay" ||
                   name == "Drv.StepTimeline.cCtrStepTimeline" ||
                   name == "FlowChartPanel.cFlowChartPanel";
        }

        private static void ChildAdded(object sender, ControlEventArgs e)
        {
            ScheduleApply(e.Control);
        }

        private static void ScheduleApply(FormsControl control)
        {
            if (control == null || control.IsDisposed || control.Disposing) return;
            var state = States.GetOrCreateValue(control);
            if (state.Pending) return;
            state.Pending = true;
            if (!control.IsHandleCreated)
            {
                control.HandleCreated += PendingHandleCreated;
                return;
            }
            try
            {
                control.BeginInvoke(new MethodInvoker(() =>
                {
                    state.Pending = false;
                    Apply(control);
                }));
            }
            catch (InvalidOperationException)
            {
                // The window can be closed/recreated between the handle check and
                // BeginInvoke. A recreated handle gets another opportunity to apply.
                state.Pending = false;
                if (!control.IsDisposed && !control.Disposing)
                {
                    control.HandleCreated -= PendingHandleCreated;
                    control.HandleCreated += PendingHandleCreated;
                }
            }
        }

        private static void PendingHandleCreated(object sender, EventArgs e)
        {
            var control = (FormsControl)sender;
            control.HandleCreated -= PendingHandleCreated;
            States.GetOrCreateValue(control).Pending = false;
            ScheduleApply(control);
        }

        private static bool IsButton(FormsControl control, ControlState state)
        {
            return state.Role == eControlThemeRole.Button || state.Role == eControlThemeRole.Menu || control is ButtonBase ||
                   (control is cCtrEffectLabel effect && effect.IsButtonStyle) ||
                   (control is Label && (control.Name.StartsWith("btn", StringComparison.OrdinalIgnoreCase) ||
                                         control.Cursor == Cursors.Hand));
        }

        private static bool IsInput(FormsControl control, ControlState state)
        {
            return state.Input || state.Role == eControlThemeRole.Input || control is TextBoxBase ||
                   control is ListControl || control is UpDownBase || control is ListView ||
                   control is TreeView || control is DataGridView;
        }

        private static bool TryMapColor(Color value, cControlPalette source, bool foreground, out Color mapped)
        {
            mapped = value;
            if (source == null || value.IsEmpty || value.A == 0) return false;
            int argb = value.ToArgb();
            if (foreground)
            {
                if (argb == source.Text.ToArgb()) mapped = Current.Text;
                else if (argb == source.InputText.ToArgb()) mapped = Current.InputText;
                else if (argb == source.DisabledText.ToArgb()) mapped = Current.DisabledText;
                else if (argb == source.HoverText.ToArgb()) mapped = Current.HoverText;
                else if (argb == source.Accent.ToArgb()) mapped = Current.Accent;
                else if (argb == source.Success.ToArgb()) mapped = Current.Success;
                else if (argb == source.Warning.ToArgb()) mapped = Current.Warning;
                else if (argb == source.Error.ToArgb()) mapped = Current.Error;
                else return false;
            }
            else
            {
                if (argb == source.Menu.ToArgb()) mapped = Current.Menu;
                else if (argb == source.BackGround.ToArgb()) mapped = Current.BackGround;
                else if (argb == source.InputBackGround.ToArgb()) mapped = Current.InputBackGround;
                else if (argb == source.Button.ToArgb()) mapped = Current.Button;
                else if (argb == source.ButtonHover.ToArgb()) mapped = Current.ButtonHover;
                else if (argb == source.Border.ToArgb()) mapped = Current.Border;
                else if (argb == source.PopupBorder.ToArgb()) mapped = Current.PopupBorder;
                else if (argb == source.Accent.ToArgb()) mapped = Current.Accent;
                else if (argb == source.SelectedBackGround.ToArgb()) mapped = Current.SelectedBackGround;
                else if (argb == source.Success.ToArgb()) mapped = Current.Success;
                else if (argb == source.Warning.ToArgb()) mapped = Current.Warning;
                else if (argb == source.Error.ToArgb()) mapped = Current.Error;
                else return false;
            }
            return true;
        }

        private static bool TryMapKnownColor(Color value, cControlPalette source, bool foreground, out Color mapped)
        {
            if (TryMapColor(value, source, foreground, out mapped) ||
                TryMapColor(value, Current, foreground, out mapped)) return true;
            // Hidden forms can have been constructed before a palette switch.
            lock (RegistryLock)
                for (int i = KnownPalettes.Count - 1; i >= 0; i--)
                    if (TryMapColor(value, KnownPalettes[i], foreground, out mapped)) return true;
            return false;
        }

        private static Color StatusText(Color original, cControlPalette source = null)
        {
            if (TryMapKnownColor(original, source, true, out var mapped)) return mapped;
            if (original.ToArgb() == Color.Red.ToArgb() || original == Color.DarkRed ||
                original == Color.Maroon || original == Color.Brown) return Current.Error;
            if (original == Color.Green || original == Color.Lime || original == Color.LimeGreen ||
                original == Color.OliveDrab) return Current.Success;
            if (original == Color.Yellow || original == Color.Orange || original == Color.Gold) return Current.Warning;
            // Map colored result/measurement labels to readable semantic colors.
            // Neutral designer text uses the common text color.
            int max = Math.Max(original.R, Math.Max(original.G, original.B));
            int min = Math.Min(original.R, Math.Min(original.G, original.B));
            if (max - min < 65) return Current.Text;
            float hue = original.GetHue();
            if (hue < 20 || hue >= 340) return Current.Error;
            if (hue < 70) return Current.Warning;
            if (hue < 165) return Current.Success;
            return Current.Accent;
        }

        private static void PaintControl(FormsControl control, ControlState state)
        {
            if (control.IsDisposed || state.Excluded || state.Role == eControlThemeRole.Preserve) return;
            var palette = Current;
            bool input = IsInput(control, state);
            bool button = IsButton(control, state);
            bool selected = state.Selected == true ||
                (control is CheckBox check && check.Appearance == Appearance.Button && check.Checked) ||
                (control is RadioButton radio && radio.Appearance == Appearance.Button && radio.Checked);
            Color back = input ? palette.InputBackGround : palette.BackGround;
            Color fore = input ? palette.InputText : StatusText(state.OriginalFore, state.ForePalette);
            if (state.Selected.HasValue) fore = input ? palette.InputText : palette.Text;
            bool mappedBack = TryMapKnownColor(state.OriginalBack, state.BackPalette, false, out var themeBack);
            if (!input && !button && mappedBack) back = themeBack;
            if (!input && !button && !mappedBack && state.Role == eControlThemeRole.Automatic &&
                state.OriginalBack.A != 0 &&
                Math.Max(state.OriginalBack.R, Math.Max(state.OriginalBack.G, state.OriginalBack.B)) -
                Math.Min(state.OriginalBack.R, Math.Min(state.OriginalBack.G, state.OriginalBack.B)) >= 65)
            {
                back = state.OriginalBack;
                // Keep status fills readable, including yellow and green indicators.
                fore = ReadableText(palette.Text, back);
            }
            if (state.OriginalBack.ToArgb() == palette.Menu.ToArgb() || state.Role == eControlThemeRole.Menu)
                back = palette.Menu;
            if (button)
            {
                back = state.Hover && control.Enabled ? palette.ButtonHover : palette.Button;
                if (state.Hover && control.Enabled) fore = palette.HoverText;
            }
            if (state.Role == eControlThemeRole.Surface) { back = palette.BackGround; fore = palette.Text; }
            if (state.Role == eControlThemeRole.Success) fore = palette.Success;
            if (state.Role == eControlThemeRole.Warning) fore = palette.Warning;
            if (state.Role == eControlThemeRole.Error) fore = palette.Error;
            if (state.Role == eControlThemeRole.Accent) fore = palette.Accent;
            if (selected) { back = palette.SelectedBackGround; fore = palette.SelectedText; }
            if (state.Role == eControlThemeRole.Menu)
            {
                back = palette.Menu;
                fore = selected ? palette.Accent : state.Hover ? palette.HoverText : palette.Text;
            }
            if (!input && !button && (back == palette.Error || back == palette.Success || back == palette.Warning))
                fore = ReadableText(fore, back);
            if (!control.Enabled) fore = palette.DisabledText;

            // Transparent labels/panels continue to show their parent's surface.
            if (!selected && !button && !input && state.Role == eControlThemeRole.Automatic && state.OriginalBack.A == 0)
                back = Color.Transparent;
            // Flat label buttons deliberately show the parent surface. Their
            // hover/selection feedback is text, rather than a rectangular fill.
            bool transparentLabel = control is Label && !(control is cCtrEffectLabel) &&
                state.OriginalBack.A == 0 &&
                (!(control is cCtrShadowLabel title) || !title.DrawGradient);
            if (transparentLabel && !input && (!selected || state.Role == eControlThemeRole.Menu))
            {
                back = Color.Transparent;
            }
            control.BackColor = back;
            control.ForeColor = fore;
            if (state.Role == eControlThemeRole.Menu && control is Label menu && menu.Image != null)
                IconTint.Apply(menu, fore);
            if (control is ButtonBase nativeButton)
            {
                nativeButton.UseVisualStyleBackColor = false;
                nativeButton.FlatStyle = FlatStyle.Flat;
                nativeButton.FlatAppearance.BorderColor = palette.Border;
                nativeButton.FlatAppearance.MouseOverBackColor = selected ? palette.SelectedBackGround : palette.ButtonHover;
                nativeButton.FlatAppearance.MouseDownBackColor = palette.SelectedBackGround;
                nativeButton.FlatAppearance.CheckedBackColor = palette.SelectedBackGround;
            }
            if (control is cCtrEffectLabel effect)
            {
                effect.StartGradientColor = back.A == 0 ? palette.BackGround : back;
                effect.EndGradientColor = effect.StartGradientColor;
            }
            if (control is cCtrShadowLabel shadow)
            {
                shadow.StartColor = back.A == 0 ? palette.BackGround : back;
                shadow.EndColor = shadow.StartColor;
                shadow.BorderColor = palette.Border;
                shadow.ShadowColor = palette.Menu;
            }
            if (control is cCtrEffectPanel panel)
            {
                panel.StartColor = back.A == 0 ? palette.BackGround : back;
                panel.EndColor = panel.StartColor;
                panel.FlatBorderColor = palette.Border;
                panel.ShadowColor = palette.Menu;
            }
            if (control is cCtrRoundedPanel rounded) rounded.BorderColor = palette.Border;
            if (control is cCtrEffectGroupBox group)
            {
                group.BackgroundColor = back;
                group.BorderColor = palette.Border;
                group.HeaderBackgroundColor = palette.Menu;
                group.HeaderBorderColor = palette.Border;
                group.HeaderTextColor = fore;
            }
            if (control is cCtrShapeButton shape)
            {
                shape.BaseColor = back;
                shape.OuterColor = state.Role == eControlThemeRole.Accent ? palette.Accent : palette.Border;
                shape.InnerColor = palette.ButtonHover;
            }
            state.LastBack = control.BackColor;
            state.LastFore = control.ForeColor;
            state.LastPalette = palette;
            control.Invalidate();
        }

        private static void ApplySpecialControl(FormsControl control, bool firstApply)
        {
            var p = Current;
            if (control is cCtrExpanderItem expander)
            {
                // The title background is a generated image, independent of the
                // panel/label BackColor. Update its source colors as well.
                expander.StartGradientColor = p.Menu;
                expander.EndGradientColor = p.Button;
                expander.ForeColor = p.Text;
            }
            if (control is cCtrRoundedTabControl tabs)
            {
                tabs.AccentColor = p.SelectedBackGround;
                tabs.SelectedTextColor = p.SelectedText;
                tabs.TabColor = p.Button;
                tabs.TabBorderColor = p.Border;
                tabs.ContentColor = p.Menu;
                tabs.BorderColor = p.Border;
            }
            if (control is ComboBox combo) combo.FlatStyle = FlatStyle.Flat;
            if (control is ListBox list && !(list is CheckedListBox) && list.DrawMode == DrawMode.Normal)
            {
                list.DrawMode = DrawMode.OwnerDrawFixed;
                list.ItemHeight = Math.Max(list.ItemHeight, list.Font.Height + 4);
                list.DrawItem += DrawListItem;
            }
            if (control is ListView listView && !listView.OwnerDraw && listView.View == View.Details)
            {
                listView.OwnerDraw = true;
                listView.DrawColumnHeader += DrawListHeader;
                listView.DrawItem += (sender, e) => e.DrawDefault = listView.View != View.Details;
                listView.DrawSubItem += DrawListSubItem;
            }
            if (control is cCtrTreeView tree)
            {
                tree.SelectColor = p.SelectedBackGround;
                tree.EndSelectColor = p.ButtonHover;
                tree.DefaultColor = p.InputBackGround;
            }
            if (control is DataGridView grid)
            {
                grid.BackgroundColor = p.InputBackGround;
                grid.GridColor = p.Border;
                grid.EnableHeadersVisualStyles = false;
                StyleCells(grid.DefaultCellStyle, p.InputBackGround, p.InputText);
                StyleCells(grid.RowsDefaultCellStyle, p.InputBackGround, p.InputText);
                StyleCells(grid.AlternatingRowsDefaultCellStyle, p.BackGround, p.InputText);
                StyleCells(grid.ColumnHeadersDefaultCellStyle, p.Menu, p.Text);
                StyleCells(grid.RowHeadersDefaultCellStyle, p.Menu, p.Text);
                // Explicit column colors otherwise override the common row defaults.
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (!column.DefaultCellStyle.BackColor.IsEmpty) column.DefaultCellStyle.BackColor = p.InputBackGround;
                    if (!column.DefaultCellStyle.ForeColor.IsEmpty)
                        column.DefaultCellStyle.ForeColor = StatusText(column.DefaultCellStyle.ForeColor);
                    column.DefaultCellStyle.SelectionBackColor = p.SelectedBackGround;
                    column.DefaultCellStyle.SelectionForeColor = p.SelectedText;
                }
                // Cell/row overrides can be assigned after loading, validation or
                // saving. Resolve their actual foreground/background on every draw.
                if (firstApply)
                {
                    grid.CellFormatting += FormatGridCell;
                    grid.EditingControlShowing += (sender, e) =>
                    {
                        e.Control.BackColor = Current.InputBackGround;
                        e.Control.ForeColor = Current.InputText;
                    };
                }
                if (grid.EditingControl != null)
                {
                    grid.EditingControl.BackColor = p.InputBackGround;
                    grid.EditingControl.ForeColor = p.InputText;
                }
            }
            if (control is TabControl nativeTabs && nativeTabs.DrawMode == TabDrawMode.Normal)
            {
                nativeTabs.DrawMode = TabDrawMode.OwnerDrawFixed;
                nativeTabs.DrawItem += DrawTab;
            }
            if (control is ToolStrip strip)
            {
                strip.Renderer = new ToolStripProfessionalRenderer(new ThemeColorTable());
                StyleItems(strip.Items);
                if (firstApply) strip.ItemAdded += (sender, e) => StyleItem(e.Item);
            }
            if (control is MonthCalendar calendar)
            {
                calendar.TitleBackColor = p.Menu;
                calendar.TitleForeColor = p.Text;
                calendar.TrailingForeColor = p.DisabledText;
            }
        }

        private static void StyleCells(DataGridViewCellStyle style, Color back, Color fore)
        {
            style.BackColor = back;
            style.ForeColor = fore;
            style.SelectionBackColor = Current.SelectedBackGround;
            style.SelectionForeColor = Current.SelectedText;
        }

        private static void FormatGridCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var style = e.CellStyle;
            Color back = style.BackColor.IsEmpty ? Current.InputBackGround : style.BackColor;
            if (TryMapKnownColor(back, null, false, out var mappedBack)) back = mappedBack;
            Color fore = style.ForeColor.IsEmpty ? Current.InputText : style.ForeColor;
            if (TryMapKnownColor(fore, null, true, out var mappedFore)) fore = mappedFore;
            style.BackColor = back;
            style.ForeColor = ReadableText(fore, back);
            style.SelectionBackColor = Current.SelectedBackGround;
            style.SelectionForeColor = ReadableText(Current.SelectedText, Current.SelectedBackGround);
        }

        private static Color ReadableText(Color fore, Color back)
        {
            if (Contrast(fore, back) >= 4.5) return fore;
            Color semantic = StatusText(fore);
            if (Contrast(semantic, back) >= 4.5) return semantic;
            Color text = Contrast(Current.InputText, back) >= Contrast(Current.SelectedText, back)
                ? Current.InputText : Current.SelectedText;
            if (Contrast(text, back) >= 4.5) return text;
            return Contrast(Color.White, back) >= Contrast(Color.Black, back) ? Color.White : Color.Black;
        }

        private static double Contrast(Color first, Color second)
        {
            double a = Luminance(first), b = Luminance(second);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        private static double Luminance(Color color)
        {
            return LinearChannel(color.R) * 0.2126 + LinearChannel(color.G) * 0.7152 + LinearChannel(color.B) * 0.0722;
        }

        private static double LinearChannel(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        private static void DrawTab(object sender, DrawItemEventArgs e)
        {
            var tabs = (TabControl)sender;
            if (e.Index < 0 || e.Index >= tabs.TabCount) return;
            bool selected = tabs.SelectedIndex == e.Index;
            using (var brush = new SolidBrush(selected ? Current.SelectedBackGround : Current.Button))
                e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, e.Bounds,
                selected ? Current.SelectedText : Current.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void DrawListItem(object sender, DrawItemEventArgs e)
        {
            var list = (ListBox)sender;
            if (e.Index < 0 || e.Index >= list.Items.Count) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var brush = new SolidBrush(selected ? Current.SelectedBackGround : Current.InputBackGround))
                e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, list.GetItemText(list.Items[e.Index]), e.Font, e.Bounds,
                !list.Enabled ? Current.DisabledText : selected ? Current.SelectedText : Current.InputText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private static void DrawListHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (var brush = new SolidBrush(Current.Menu)) e.Graphics.FillRectangle(brush, e.Bounds);
            using (var pen = new Pen(Current.Border))
                e.Graphics.DrawLine(pen, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, ((ListView)sender).Font, e.Bounds,
                Current.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void DrawListSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            var list = (ListView)sender;
            // Native rendering retains checkboxes, state icons and image placement.
            if (list.CheckBoxes || list.SmallImageList != null || list.StateImageList != null)
            {
                e.DrawDefault = true;
                return;
            }
            bool selected = e.Item.Selected && (list.Focused || !list.HideSelection) &&
                (list.FullRowSelect || e.ColumnIndex == 0);
            using (var brush = new SolidBrush(selected ? Current.SelectedBackGround : Current.InputBackGround))
                e.Graphics.FillRectangle(brush, e.Bounds);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            if (e.Header.TextAlign == HorizontalAlignment.Right) flags |= TextFormatFlags.Right;
            else if (e.Header.TextAlign == HorizontalAlignment.Center) flags |= TextFormatFlags.HorizontalCenter;
            Color text = selected ? Current.SelectedText : StatusText(e.SubItem.ForeColor);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.SubItem.Font, e.Bounds,
                list.Enabled ? text : Current.DisabledText, flags);
        }

        private static void StyleItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items) StyleItem(item);
        }

        private static void StyleItem(ToolStripItem item)
        {
            item.BackColor = Current.Menu;
            item.ForeColor = Current.Text;
            if (item is ToolStripDropDownItem dropdown) Apply(dropdown.DropDown);
            if (item is ToolStripControlHost host) Apply(host.Control);
        }

        private sealed class ThemeColorTable : ProfessionalColorTable
        {
            public ThemeColorTable() { UseSystemColors = false; }
            public override Color ToolStripDropDownBackground => Current.Menu;
            public override Color MenuBorder => Current.Border;
            public override Color MenuItemBorder => Current.Border;
            public override Color MenuItemSelected => Current.ButtonHover;
            public override Color MenuItemSelectedGradientBegin => Current.ButtonHover;
            public override Color MenuItemSelectedGradientEnd => Current.ButtonHover;
            public override Color MenuItemPressedGradientBegin => Current.Button;
            public override Color MenuItemPressedGradientMiddle => Current.Button;
            public override Color MenuItemPressedGradientEnd => Current.Button;
            public override Color ImageMarginGradientBegin => Current.Menu;
            public override Color ImageMarginGradientMiddle => Current.Menu;
            public override Color ImageMarginGradientEnd => Current.Menu;
            public override Color ToolStripGradientBegin => Current.Menu;
            public override Color ToolStripGradientMiddle => Current.Menu;
            public override Color ToolStripGradientEnd => Current.Menu;
            public override Color SeparatorDark => Current.Border;
            public override Color SeparatorLight => Current.Menu;
        }

        private static void AppearanceChanged(object sender, EventArgs e)
        {
            var control = (FormsControl)sender;
            if (States.TryGetValue(control, out var state)) PaintControl(control, state);
        }

        private static void MouseEntered(object sender, EventArgs e)
        {
            var control = (FormsControl)sender;
            var state = States.GetOrCreateValue(control);
            if (!IsButton(control, state)) return;
            state.Hover = true;
            PaintControl(control, state);
        }

        private static void MouseLeft(object sender, EventArgs e)
        {
            var control = (FormsControl)sender;
            var state = States.GetOrCreateValue(control);
            if (!IsButton(control, state)) return;
            state.Hover = false;
            PaintControl(control, state);
        }
    }

    public class cThemedForm : Form, IControlThemeAware
    {
        internal bool ThemeReady { get; private set; }

        void IControlThemeAware.ApplyTheme(cControlPalette palette)
        {
            OnThemeChanged(palette);
        }

        protected virtual void OnThemeChanged(cControlPalette palette) { }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ThemeReady = true;
            cControlTheme.Apply(this);
        }
    }

    /// <summary>A popup frame that stays visible above dock-filled content.</summary>
    public class cThemedPopupForm : cThemedForm
    {
        protected const int PopupBorderThickness = 2;
        private Panel[] mPopupEdges;
        private bool mArrangingPopupEdges;

        public cThemedPopupForm()
        {
            Padding = new Padding(PopupBorderThickness);
        }

        protected override void OnThemeChanged(cControlPalette palette)
        {
            base.OnThemeChanged(palette);
            if (mPopupEdges != null)
                foreach (Panel edge in mPopupEdges) edge.BackColor = palette.PopupBorder;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!cControlTheme.Enabled || !TopLevel || IsDisposed || Disposing ||
                DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            // Retain existing content margins while reserving the frame for
            // DockStyle.Fill controls in popups that previously had no padding.
            Padding = new Padding(
                Math.Max(Padding.Left, PopupBorderThickness),
                Math.Max(Padding.Top, PopupBorderThickness),
                Math.Max(Padding.Right, PopupBorderThickness),
                Math.Max(Padding.Bottom, PopupBorderThickness));

            if (mPopupEdges == null)
            {
                var edges = new Panel[4];
                for (int i = 0; i < edges.Length; i++)
                {
                    edges[i] = new PopupEdge
                    {
                        Name = "themePopupEdge" + i,
                        BackColor = cControlTheme.Current.PopupBorder,
                        TabStop = false,
                        Margin = System.Windows.Forms.Padding.Empty
                    };
                    // The frame color must not be replaced by the normal panel color.
                    cControlTheme.Exclude(edges[i]);
                }
                mPopupEdges = edges;
                Controls.AddRange(edges);
            }
            ArrangePopupEdges();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            ArrangePopupEdges();
        }

        private void ArrangePopupEdges()
        {
            if (mPopupEdges == null || mArrangingPopupEdges || IsDisposed || Disposing) return;
            mArrangingPopupEdges = true;
            try
            {
                int width = ClientSize.Width;
                int height = ClientSize.Height;
                int thickness = Math.Min(PopupBorderThickness, Math.Min(width, height));
                mPopupEdges[0].SetBounds(0, 0, width, thickness);
                mPopupEdges[1].SetBounds(0, height - thickness, width, thickness);
                mPopupEdges[2].SetBounds(0, 0, thickness, height);
                mPopupEdges[3].SetBounds(width - thickness, 0, thickness, height);
                bool raiseFrame = false;
                foreach (Panel edge in mPopupEdges)
                {
                    edge.Visible = TopLevel;
                    if (edge.Parent == this && Controls.GetChildIndex(edge) >= mPopupEdges.Length)
                        raiseFrame = true;
                }
                // Avoid continuously reordering the four edges during layout.
                if (raiseFrame)
                    foreach (Panel edge in mPopupEdges)
                        if (edge.Parent == this) edge.BringToFront();
            }
            finally { mArrangingPopupEdges = false; }
        }

        private sealed class PopupEdge : Panel
        {
            protected override void WndProc(ref Message m)
            {
                const int WM_NCHITTEST = 0x0084;
                if (m.Msg == WM_NCHITTEST)
                {
                    // The decorative frame must not capture input or focus.
                    m.Result = new IntPtr(-1); // HTTRANSPARENT
                    return;
                }
                base.WndProc(ref m);
            }
        }
    }

    public class cThemedUserControl : UserControl
    {
        internal bool ThemeReady { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ThemeReady = true;
            cControlTheme.Apply(this);
        }
    }
}
