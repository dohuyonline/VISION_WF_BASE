using System;
using System.Drawing;

namespace ControlTreeView
{
    /// <summary>
    /// The bitmaps for plus and minus buttons of nodes.
    /// </summary>
    public struct sTreeViewPlusMinus
    {
        public Bitmap   Plus    {get; private set; }
        public Bitmap   Minus   {get; private set; }
        public Size     Size    {get; private set; }

        public sTreeViewPlusMinus(Bitmap pPlus, Bitmap pMinus)
        {
            if (pPlus.Size != pMinus.Size) throw new ArgumentException("Images are of different sizes");
            Size  = pPlus.Size;
            Plus  = pPlus;
            Minus = pMinus;
        }
    }
}