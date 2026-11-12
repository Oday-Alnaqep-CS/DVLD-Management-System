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
    public partial class FrmListApplicationTypes : Form
    {
        public static DataTable _dtAllApplicationTypes;
        public FrmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void FrmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _ApplyCleanGridViewStyle();
            _LoadApplicationTypeInfo();

        }

        private void _ApplyCleanGridViewStyle()
        {

            dgvApplicationType.EnableHeadersVisualStyles = true;
            dgvApplicationType.BackgroundColor = Color.White;
            dgvApplicationType.BorderStyle = BorderStyle.Fixed3D;
            dgvApplicationType.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvApplicationType.GridColor = Color.FromArgb(224, 224, 224);
            dgvApplicationType.AllowUserToAddRows = false;


            dgvApplicationType.ColumnHeadersHeight = 30;
            dgvApplicationType.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvApplicationType.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvApplicationType.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvApplicationType.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvApplicationType.RowTemplate.Height = 20;
            dgvApplicationType.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplicationType.DefaultCellStyle.BackColor = Color.White;
            dgvApplicationType.DefaultCellStyle.ForeColor = Color.Black;
            dgvApplicationType.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvApplicationType.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvApplicationType.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvApplicationType.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvApplicationType.RowHeadersVisible = false;
            dgvApplicationType.AllowUserToResizeRows = false;
            dgvApplicationType.AllowUserToResizeColumns = true;
            dgvApplicationType.ScrollBars = ScrollBars.Both;
        }

        private void dgvApplicationType_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvApplicationType.ClearSelection();

                dgvApplicationType.Rows[e.RowIndex].Selected = true;

                dgvApplicationType.CurrentCell = dgvApplicationType.Rows[e.RowIndex].Cells[0];
            }
        }

        private void _LoadApplicationTypeInfo()
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllAplicationType();

            if (_dtAllApplicationTypes != null && _dtAllApplicationTypes.Rows.Count > 0)
            {
                lblRecords.Text = "# Records : " + _dtAllApplicationTypes.Rows.Count;

                dgvApplicationType.RowTemplate.Height = 35;
                dgvApplicationType.DataSource = _dtAllApplicationTypes;


                dgvApplicationType.Columns[0].HeaderText = "ID";
                dgvApplicationType.Columns[0].Width = 80;

                dgvApplicationType.Columns[1].HeaderText = "Title";
                dgvApplicationType.Columns[1].Width = 350;

                dgvApplicationType.Columns[2].HeaderText = "Fees";
                dgvApplicationType.Columns[2].Width = 130;
            }
            else
            {
                lblRecords.Text = "# Records : 0";
                dgvApplicationType.DataSource = null;

                MessageBox.Show("No ApplicationType found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddNewApplicationType_Click(object sender, EventArgs e)
        {
            FrmAddUpdateApplicationType frm = new FrmAddUpdateApplicationType();
            frm.ShowDialog();
            FrmManageApplicationTypes_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdateApplicationType frm = new FrmAddUpdateApplicationType((int)dgvApplicationType.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmManageApplicationTypes_Load(null, null);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
