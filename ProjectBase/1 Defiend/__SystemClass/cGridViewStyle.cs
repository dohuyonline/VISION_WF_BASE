using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisionBase
{
    public class cGridViewStyle
    {
        
        public static void SetGridViewStyle(DataGridView pDg)
        {
            pDg.EditingControlShowing += dg_EditingControlShowing;
            pDg.KeyDown += pDg_KeyDown;
            pDg.DataError += pDg_DataError;
            pDg.MouseDown +=PDg_MouseDown;
            pDg.CellValueChanged +=PDg_CellValueChanged;
            //pDg.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private static void PDg_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dg = sender as DataGridView;

            if (e.RowIndex >= 0 && dg.RowCount > e.RowIndex)
            {
                dg[e.ColumnIndex, e.RowIndex].Style.ForeColor = cStyle.Accent;
            }
        }


        private static void PDg_MouseDown(object sender, MouseEventArgs e)
        {
            //DataGridView dg = sender as DataGridView;
            //dg.EndEdit();
        }

        private static void pDg_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private static void pDg_KeyDown(object sender, KeyEventArgs e)
        {
            DataGridView dg = sender as DataGridView;

            if(dg.SelectedCells.Count > 0)
            {
                if(e.Control && e.KeyCode == Keys.V)
                {
                    string txt = Clipboard.GetText();

                    if(string.IsNullOrWhiteSpace(txt)) return;

                    dg.SelectedCells[0].Value = txt;
                }
                else if(e.KeyCode == Keys.Delete)
                {
                    if(dg.SelectedCells[0] is DataGridViewTextBoxCell &&  dg.SelectedCells[0].ReadOnly == false) dg.SelectedCells[0].Value = "";
                    
                }
            }
        }


        private static void dg_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewComboBoxEditingControl box)
                {
                    box.Enter -= box_Enter;
                    box.Enter += box_Enter;

                    box.Tag = sender;
                }
            }
            catch (Exception)
            {
            }


        }

        private static void box_Enter(object sender, EventArgs e)
        {
            try
            {
                ComboBox box = sender as ComboBox;
                box.DroppedDown = true;
            }
            catch (Exception)
            {
            }
        }
    }
}
