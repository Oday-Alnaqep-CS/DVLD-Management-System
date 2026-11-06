using DVLD_Buisness;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
#pragma warning disable 

namespace DVLD_Project
{
    public partial class FrmListPeople : Form
    {

        private int _Records;
        public FrmListPeople()
        {
            InitializeComponent();
        }

        private void frmPeople_Load(object sender, EventArgs e)
        {
            _ApplyCleanGridViewStyle();
            _LoadPersonsInfo();

          //  btnAddNewPerson.Image = IconChar.UserPlus.ToBitmap(Color.Blue);
        }

        private void _LoadPersonsInfo()
        {
            DataTable dtPerson = clsPerson.GetAllPersons();

            
            if (dtPerson != null && dtPerson.Rows.Count > 0)
            {
                _Records = dtPerson.Rows.Count;
                lblRecords.Text = "# Records : " + _Records;

                DataGridViewAllPerson.RowTemplate.Height = 35;
                DataGridViewAllPerson.DataSource = dtPerson;
            }
            else
            {
                _Records = 0;
                lblRecords.Text = "# Records : 0";
                DataGridViewAllPerson.DataSource = null;  

                MessageBox.Show("No person found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _ApplyCleanGridViewStyle()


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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }


        protected override CreateParams CreateParams


        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

    }
}
