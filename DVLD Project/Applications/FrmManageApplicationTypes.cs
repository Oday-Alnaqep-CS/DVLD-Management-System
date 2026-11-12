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

            dgvApplicationypes.EnableHeadersVisualStyles = true;
            dgvApplicationypes.BackgroundColor = Color.White;
            dgvApplicationypes.BorderStyle = BorderStyle.Fixed3D;
            dgvApplicationypes.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvApplicationypes.GridColor = Color.FromArgb(224, 224, 224);
            dgvApplicationypes.AllowUserToAddRows = false;


            dgvApplicationypes.ColumnHeadersHeight = 30;
            dgvApplicationypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvApplicationypes.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvApplicationypes.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvApplicationypes.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvApplicationypes.RowTemplate.Height = 20;
            dgvApplicationypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplicationypes.DefaultCellStyle.BackColor = Color.White;
            dgvApplicationypes.DefaultCellStyle.ForeColor = Color.Black;
            dgvApplicationypes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvApplicationypes.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvApplicationypes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvApplicationypes.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvApplicationypes.RowHeadersVisible = false;
            dgvApplicationypes.AllowUserToResizeRows = false;
            dgvApplicationypes.AllowUserToResizeColumns = true;
            dgvApplicationypes.ScrollBars = ScrollBars.Both;
        }

        private void dgvApplicationType_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvApplicationypes.ClearSelection();

                dgvApplicationypes.Rows[e.RowIndex].Selected = true;

                dgvApplicationypes.CurrentCell = dgvApplicationypes.Rows[e.RowIndex].Cells[0];
            }
        }

        private void _LoadApplicationTypeInfo()
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllAplicationType();

            if (_dtAllApplicationTypes != null && _dtAllApplicationTypes.Rows.Count > 0)
            {
                lblRecords.Text = "# Records : " + _dtAllApplicationTypes.Rows.Count;

                dgvApplicationypes.RowTemplate.Height = 35;
                dgvApplicationypes.DataSource = _dtAllApplicationTypes;


                dgvApplicationypes.Columns[0].HeaderText = "ID";
                dgvApplicationypes.Columns[0].Width = 80;

                dgvApplicationypes.Columns[1].HeaderText = "Title";
                dgvApplicationypes.Columns[1].Width = 350;

                dgvApplicationypes.Columns[2].HeaderText = "Fees";
                dgvApplicationypes.Columns[2].Width = 130;
            }
            else
            {
                lblRecords.Text = "# Records : 0";
                dgvApplicationypes.DataSource = null;

                MessageBox.Show("No ApplicationType found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddNewApplicationType_Click(object sender, EventArgs e)
        {
            FrmUpdateApplicationType frm = new FrmUpdateApplicationType();
            frm.ShowDialog();
            FrmManageApplicationTypes_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUpdateApplicationType frm = new FrmUpdateApplicationType((int)dgvApplicationypes.CurrentRow.Cells[0].Value);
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
