using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class FrmManageTestType : Form
    {

        public static DataTable _dtAllTestTypes;
        public FrmManageTestType()
        {
            InitializeComponent();
        }

        private void FrmManageTestType_Load(object sender, EventArgs e)
        {

            _ApplyCleanGridViewStyle();
            _LoadApplicationTypeInfo();

        }

        private void _ApplyCleanGridViewStyle()
        {

            dgvTestType.EnableHeadersVisualStyles = true;
            dgvTestType.BackgroundColor = Color.White;
            dgvTestType.BorderStyle = BorderStyle.Fixed3D;
            dgvTestType.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvTestType.GridColor = Color.FromArgb(224, 224, 224);
            dgvTestType.AllowUserToAddRows = false;


            dgvTestType.ColumnHeadersHeight = 30;
            dgvTestType.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTestType.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvTestType.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvTestType.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvTestType.RowTemplate.Height = 20;
            dgvTestType.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTestType.DefaultCellStyle.BackColor = Color.White;
            dgvTestType.DefaultCellStyle.ForeColor = Color.Black;
            dgvTestType.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvTestType.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvTestType.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvTestType.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvTestType.RowHeadersVisible = false;
            dgvTestType.AllowUserToResizeRows = false;
            dgvTestType.AllowUserToResizeColumns = true;
            dgvTestType.ScrollBars = ScrollBars.Both;
        }

        private void dgvTestType_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvTestType.ClearSelection();

                dgvTestType.Rows[e.RowIndex].Selected = true;

                dgvTestType.CurrentCell = dgvTestType.Rows[e.RowIndex].Cells[0];
            }
        }

        private void _LoadApplicationTypeInfo()
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();

            if (_dtAllTestTypes != null && _dtAllTestTypes.Rows.Count > 0)
            {
                lblRecords.Text = "# Records : " + _dtAllTestTypes.Rows.Count;

                dgvTestType.RowTemplate.Height = 35;
                dgvTestType.DataSource = _dtAllTestTypes;


                dgvTestType.Columns[0].HeaderText = "ID";
                dgvTestType.Columns[0].Width = 60;

                dgvTestType.Columns[1].HeaderText = "Title";
                dgvTestType.Columns[1].Width = 200;

                dgvTestType.Columns[2].HeaderText = "Description";
                dgvTestType.Columns[2].Width = 350;

                dgvTestType.Columns[3].HeaderText = "Fees";
                dgvTestType.Columns[3].Width = 100;
            }
            else
            {
                lblRecords.Text = "# Records : 0";
                dgvTestType.DataSource = null;

                MessageBox.Show("No Test Type found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddNewApplicationType_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Adding a new test type is currently not authorized.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
            this.Close();  
            return;
        }

        private void EditTestMenuItem_Click(object sender, EventArgs e)
        {
            FrmUpdateTestType frm = new FrmUpdateTestType((int)dgvTestType.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmManageTestType_Load(null, null);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
