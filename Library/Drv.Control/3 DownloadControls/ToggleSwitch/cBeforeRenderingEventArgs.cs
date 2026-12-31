
using DownloadControls.ToggleSwitch.Renders;

namespace DownloadControls.ToggleSwitch
{
    public class cBeforeRenderingEventArgs
    {
        public cToggleSwitchRendererBase Renderer { get; set; }

        public cBeforeRenderingEventArgs(cToggleSwitchRendererBase renderer)
        {
            Renderer = renderer;
        }
    }
}
