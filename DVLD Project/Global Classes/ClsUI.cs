using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course19
{
    public class clsUI
    {
        static public void MauseEnterLeave(Control control, int width, int hight)
        {
            control.Height = hight;
            control.Width = width;
        }


        static public string ImagePath { set; get; }



        public static void ApplyCleanGridViewStyle(DataGridView DataGridViewAllPerson)


        {

            DataGridViewAllPerson.EnableHeadersVisualStyles = false;
            DataGridViewAllPerson.BackgroundColor = Color.FromArgb(15, 23, 42);
            DataGridViewAllPerson.BorderStyle = BorderStyle.None;
            DataGridViewAllPerson.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            DataGridViewAllPerson.GridColor = Color.FromArgb(30, 40, 60);


            DataGridViewAllPerson.ColumnHeadersHeight = 40;
            DataGridViewAllPerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DataGridViewAllPerson.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 30, 50);
            DataGridViewAllPerson.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DataGridViewAllPerson.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            DataGridViewAllPerson.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);


            DataGridViewAllPerson.RowTemplate.Height = 70;
            DataGridViewAllPerson.DefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            DataGridViewAllPerson.DefaultCellStyle.ForeColor = Color.White;
            DataGridViewAllPerson.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 58, 138);
            DataGridViewAllPerson.DefaultCellStyle.SelectionForeColor = Color.Cyan;
            DataGridViewAllPerson.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            DataGridViewAllPerson.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Change size of Image 
            DataGridViewAllPerson.RowsDefaultCellStyle.Padding = new Padding(3, 3, 3, 3);


            DataGridViewAllPerson.RowHeadersVisible = false;
            DataGridViewAllPerson.AllowUserToResizeRows = false;
            DataGridViewAllPerson.AllowUserToResizeColumns = true;
            DataGridViewAllPerson.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            DataGridViewAllPerson.ScrollBars = ScrollBars.Both;


            if (DataGridViewAllPerson.Columns["Profile"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 90;
            }
        }
    }
}

