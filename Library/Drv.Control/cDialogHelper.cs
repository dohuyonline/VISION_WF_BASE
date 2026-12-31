using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

public static class cDialogHelper
{
    public static string SelectImageFile(Form owner)
    {
        if (owner == null || owner.IsDisposed)
            return string.Empty;

        if (owner.InvokeRequired)
        {
            return (string)owner.Invoke(
                new Func<string>(() => SelectImageFile(owner)));
        }

        using (OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Title = "Select Image File";
            dialog.Filter =
                "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff|" +
                "All Files|*.*";

            dialog.Multiselect = false;
            dialog.CheckFileExists = true;

            return dialog.ShowDialog(owner) == DialogResult.OK
                ? dialog.FileName
                : string.Empty;
        }
    }
    
    public static string SelectImageFileSTA()
    {
        string selectedFile = string.Empty;

        Thread thread = new Thread(() =>
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Image";
                dialog.Filter = "Image Files|*.bmp;*.png;*.jpg;*.tif|All Files|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                    selectedFile = dialog.FileName;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;

        thread.Start();
        thread.Join();

        return selectedFile;
    }
}