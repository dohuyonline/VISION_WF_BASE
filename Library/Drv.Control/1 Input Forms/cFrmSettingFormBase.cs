using System;
using System.Drawing;
using System.Windows.Forms;


namespace Drv.Control.Input
{
    public partial class cFrmSettingFormBase<T> :Drv.Control.cThemedPopupForm
    {
        private string mDiscriptionText = "";
        private string mAdditionalText = "";

        protected T OriginalValue;

        public T Value { get; protected set; }

        public string DiscriptionText
        {
            get
            {
                return mDiscriptionText;
            }
            protected set
            {
                if(mDiscriptionText != value)
                {
                    mDiscriptionText = value;
                    lbDecText.Text = $"{mDiscriptionText}{mAdditionalText}";
                }
            }
        }

        public string AdditionalText
        {
            get
            {
                return mAdditionalText;
            }
            protected set
            {
                if(mAdditionalText != value)
                {
                    mAdditionalText = value;
                    lbDecText.Text = $"{mDiscriptionText}{mAdditionalText}";
                }
            }
        }

        public cFrmSettingFormBase()
        {
            InitializeComponent();

            spnDiscription.Panel1Collapsed = true;
        }

        private void btnOkCancelClick(object pSender, EventArgs p)
        {
            Value = OriginalValue;
            Close();
        }

        public void Setimage(Image pImg)
        {
            if(pImg == null) return;
            spnDiscription.Panel1Collapsed = false;
            lbDecImage.BackgroundImage = pImg;
        }


    }
}