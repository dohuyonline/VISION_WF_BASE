using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.ListViewItem;

namespace Drv.Util
{
    public class cCsv
    {
        public static bool SaveGridViewToCsv(string strFileName, DataGridView dgvGrid)
        {
            FileStream fsStream = null;
            StreamWriter swExportCSV = null;
            try
            {
                string strDelimiter = ",";
                fsStream = new FileStream(strFileName, FileMode.OpenOrCreate, FileAccess.Write);
                swExportCSV = new StreamWriter(fsStream, Encoding.UTF8);


                for (int nPos = 0; nPos < dgvGrid.Columns.Count; nPos++)
                {
                    swExportCSV.Write(dgvGrid.Columns[nPos].HeaderText);
                    if (nPos != dgvGrid.Columns.Count - 1)
                        swExportCSV.Write(strDelimiter);
                }

                foreach (DataGridViewRow row in dgvGrid.Rows)
                {
                    swExportCSV.Write(swExportCSV.NewLine);
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        swExportCSV.Write(cell.Value.ToString());
                        swExportCSV.Write(strDelimiter);
                    }
                }
                swExportCSV.Flush();

                return true;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (swExportCSV != null) swExportCSV.Dispose();
                if (fsStream != null) fsStream.Dispose();
            }
        }

        public static bool SaveListViewToCsv(string strFileName, ListView livstview)
        {
            FileStream fsStream = null;
            StreamWriter swExportCSV = null;
            try
            {
                string strDelimiter = ",";
                fsStream = new FileStream(strFileName, FileMode.OpenOrCreate, FileAccess.Write);
                swExportCSV = new StreamWriter(fsStream, Encoding.UTF8);

                //리스트의 열
                for (int nPos = 0; nPos < livstview.Columns.Count; nPos++)
                {
                    swExportCSV.Write(livstview.Columns[nPos].Text);
                    if (nPos != livstview.Columns.Count - 1)
                        swExportCSV.Write(strDelimiter);
                }

                foreach (ListViewItem item in livstview.Items)
                {
                    swExportCSV.Write(swExportCSV.NewLine);
                    foreach (ListViewSubItem cell in item.SubItems)
                    {
                        swExportCSV.Write(cell.Text.ToString());
                        swExportCSV.Write(strDelimiter);
                    }
                }
                swExportCSV.Flush();

                return true;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (swExportCSV != null) swExportCSV.Dispose();
                if (fsStream != null) fsStream.Dispose();
            }
        }


        public static bool SaveObjectPropertyToCsv<T>(string strFileName, params T[] pData)
        {
            FileStream fsStream = null;
            StreamWriter swExportCSV = null;
            try
            {
                string strDelimiter = ",";
                fsStream = new FileStream(strFileName, FileMode.OpenOrCreate, FileAccess.Write);
                swExportCSV = new StreamWriter(fsStream, Encoding.UTF8);

                Type fieldsType = typeof(T);
                PropertyInfo[] Properties = fieldsType.GetProperties();

                foreach (PropertyInfo info in Properties)
                {
                    swExportCSV.Write(info.Name);
                    swExportCSV.Write(strDelimiter);
                }


                foreach (T row in pData)
                {
                   
                    swExportCSV.Write(swExportCSV.NewLine);
                    foreach (PropertyInfo info in Properties)
                    {
                        object value = null;
                        if (cReflector.GetProperty<T>(info.Name, row, ref value))
                        {
                            swExportCSV.Write(value.ToString());
                            swExportCSV.Write(strDelimiter);
                        }
                    }
                }
                swExportCSV.Flush();

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                if (swExportCSV != null) swExportCSV.Dispose();
                if (fsStream != null) fsStream.Dispose();
            }
        }
    }
}
