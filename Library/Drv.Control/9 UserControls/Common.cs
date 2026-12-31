
namespace Drv.Control
{
    public enum ePanelStyle
    {
        Lowered,
        Raised,
        Flat
    }

    public enum eShadowMode
    {
        ForwardDiagonal = 0,
        Surrounded = 1,
        Dropped = 2
    }

    public enum ePanelGradientMode
    {
        None = -1,
        BackwardDiagonal = 3,
        ForwardDiagonal = 2,
        Horizontal = 0,
        Vertical = 1
    }

    public enum eImageButtonStyle
    {
        Default,
        Flat
    };

    public enum eImageButtonState 
    { 
        None, 
        Hover, 
        Pressed 
    };

    public enum eGroupBoxBorderType
    {
        None,
        RoundRectangle
    }

    public enum ePictureRectangleType
    {
        Rectangle,
        FillRectangle
    }

    public enum eShapeStyle
    {
        Rectangle,
        Circle
    }

        public enum ePadType
    {
        None,

        NumDouble,

        NumInt,

        Bool,

        Text,

        Folder,

        IP

    }
}
