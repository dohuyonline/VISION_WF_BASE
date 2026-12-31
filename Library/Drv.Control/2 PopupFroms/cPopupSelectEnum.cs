using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cPopupSelectEnum:Drv.Control.cThemedPopupForm
    {
        #region < Properties >
        private readonly Type mEnumType = null;
        public dynamic Selected { get; private set; } 
        #endregion

        #region < Constructors >
        public cPopupSelectEnum(Type pType, Enum pDefaultSelect,params Enum [] pSelectList)
        {
            InitializeComponent();
            Selected = pDefaultSelect;
            mEnumType = pType;
            if (pType.IsEnum)
            {
                MakeButton(pDefaultSelect, pSelectList);
            }
        }

        public cPopupSelectEnum(dynamic pDefaultSelect, dynamic pSelectList)
        {
            InitializeComponent();

            mEnumType = pDefaultSelect.GetType();
            MakeButton(pDefaultSelect, pSelectList);
            
        }

        public cPopupSelectEnum(Type pType,Enum pDefaultSelect)
        {
            InitializeComponent();

            mEnumType = pType;
            if (pType.IsEnum)
            {
                List<Enum> list = new List<Enum>();

                foreach (Enum e in Enum.GetValues(mEnumType)) list.Add(e);
                MakeButton(pDefaultSelect, list.ToArray());
            }

        }

        public cPopupSelectEnum(Type pType,dynamic pDefaultSelect): this(pType,(Enum)pDefaultSelect)
        {

        }

        public cPopupSelectEnum(Type pType)
        {
            InitializeComponent();
            mEnumType = pType;
            if (pType.IsEnum)
            {
                List<Enum> list = new List<Enum>();

                foreach (Enum e in Enum.GetValues(mEnumType)) list.Add(e);
                if (list.Count > 0)
                {
                    MakeButton(list[0],list.ToArray());
                }
            }
        }

        #endregion

        #region < Events >
        private void PopupLogin_Load(object sender, EventArgs e)
        {

        }

        private void SelectedEvent(object sender, EventArgs e)
        {
            SetButtonStyle(sender);
            if (sender is cCtrEffectLabel btn)
            {
                if (mEnumType != null && mEnumType.IsEnum)
                    Selected = (Enum)btn.Tag;
                else
                    Selected = btn.Tag;

            }
            DialogResult    = DialogResult.OK;
        } 
        #endregion

        #region < Methods >

        private void MakeButton(dynamic pDefaultSelect, dynamic pSelectList)
        {
            int LocX; int LocY; LocX = LocY = 0;

            pnSelectLevel.Controls.Clear();

            foreach (dynamic e in pSelectList)
            {
                cCtrEffectLabel elb = new cCtrEffectLabel
                {
                    Name               = e.ToString(),
                    Text               = e.ToString(),
                    BorderStyle        = Border3DStyle.RaisedOuter,
                    DirectionVertical  = false,
                    Dock               = DockStyle.None,
                    EndGradientColor   = Color.LightGray,
                    Font               = new Font("Arial", 12F, FontStyle.Bold),
                    ForeColor          = Color.DimGray,
                    GradientMode       = System.Drawing.Drawing2D.LinearGradientMode.Vertical,
                    Padding            = new Padding(20, 0, 0, 0),
                    ShapeStyle         = eShapeStyle.Rectangle,
                    Size               = new Size(150, 70),
                    StartGradientColor = Color.Silver,
                    TextAlign          = ContentAlignment.MiddleLeft,
                    Location           = new Point(LocX, LocY)
                };
                LocX += elb.Size.Width;
                if (LocX >= elb.Size.Width * 4)
                {
                    LocX = 0;
                    LocY += elb.Size.Height;
                }
                elb.Click += SelectedEvent;
                elb.Tag = e;
                cControlTheme.SetRole(elb, eControlThemeRole.Button);

                pnSelectLevel.Controls.Add(elb);
                if (pDefaultSelect != null && pDefaultSelect.Equals(e)) SetButtonStyle(elb);
            }

            Width  = pSelectList.Length < 4 ? pSelectList.Length * 150 + 20 : 620;
            Height = pSelectList.Length % 4 == 0 ? 70 * ((pSelectList.Length / 4) + 1) + 3 : 70 * ((pSelectList.Length / 4) + 2) + 3;
            
        }

        protected void SetButtonStyle(object pLabelButton)
        {
            cCtrEffectLabel btn = pLabelButton as cCtrEffectLabel;

            foreach (cCtrEffectLabel lb in pnSelectLevel.Controls.OfType<cCtrEffectLabel>())
            {
                if (lb.Equals(btn))
                {
                    cControlTheme.SetSelected(lb, true);
                    lb.BorderStyle = Border3DStyle.SunkenInner;
                }
                else
                {
                    cControlTheme.SetSelected(lb, false);
                    lb.BorderStyle = Border3DStyle.RaisedOuter;
                }
            }
        } 
        #endregion

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
