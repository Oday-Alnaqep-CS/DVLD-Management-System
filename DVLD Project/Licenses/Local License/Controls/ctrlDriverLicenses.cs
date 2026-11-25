using DVLD_Buisness;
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

namespace DVLD_Project
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID = -1;
        private clsDriver _Driver;
        private DataTable _dtDriverLocalLicensesHistory;
        private DataTable _dtDriverInternationalLicensesHistory;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.Find(_DriverID);
            if (_Driver == null)
            {
                MessageBox.Show("This Driver is not found with id " + _DriverID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _ApplyCleanGridViewStyle(dgvLocalLicenseHistory);
            _ApplyCleanGridViewStyle(dgvInternationalLicenseHistory);
            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();

        }
        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);
            if (_Driver == null)
            {
                MessageBox.Show("This Person is not found with id " + PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;
            
            _ApplyCleanGridViewStyle(dgvLocalLicenseHistory);
            _ApplyCleanGridViewStyle(dgvInternationalLicenseHistory);
            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();

        }

        private void _LoadLocalLicenseInfo()
        {
            _dtDriverLocalLicensesHistory = clsLicense.GetDriverLicenses(_DriverID);
            dgvLocalLicenseHistory.DataSource = _dtDriverLocalLicensesHistory;
         

            if (dgvLocalLicenseHistory.Rows.Count > 0)
            {
                dgvLocalLicenseHistory.Columns[0].Width = 90;
                dgvLocalLicenseHistory.Columns[0].HeaderText = "Lic.ID";

                dgvLocalLicenseHistory.Columns[1].Width = 90;
                dgvLocalLicenseHistory.Columns[1].HeaderText = "App.ID";

                dgvLocalLicenseHistory.Columns[2].Width = 300;
                dgvLocalLicenseHistory.Columns[2].HeaderText = "Class Name";

                dgvLocalLicenseHistory.Columns[3].Width = 150;
                dgvLocalLicenseHistory.Columns[3].HeaderText = "Issue Date";

                dgvLocalLicenseHistory.Columns[4].Width = 150;
                dgvLocalLicenseHistory.Columns[4].HeaderText = "Expiration Date";

                dgvLocalLicenseHistory.Columns[5].Width = 110;
                dgvLocalLicenseHistory.Columns[5].HeaderText = "Is Active";
            }

            lblLocalLicensCount.Text = "#Records : " + dgvLocalLicenseHistory.Rows.Count.ToString();
        }

        private void _LoadInternationalLicenseInfo()
        {
            _dtDriverInternationalLicensesHistory = clsInternationalLicense.GetDriverInternationalLicenses(_DriverID);
            dgvInternationalLicenseHistory.DataSource = _dtDriverInternationalLicensesHistory;
            if (dgvInternationalLicenseHistory.Rows.Count > 0)
            {
                dgvInternationalLicenseHistory.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenseHistory.Columns[0].Width = 110;

                dgvInternationalLicenseHistory.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenseHistory.Columns[1].Width = 120;

                dgvInternationalLicenseHistory.Columns[2].HeaderText = "License ID";
                dgvInternationalLicenseHistory.Columns[2].Width = 85;

                dgvInternationalLicenseHistory.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicenseHistory.Columns[3].Width = 120;

                dgvInternationalLicenseHistory.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicenseHistory.Columns[4].Width = 120;

                dgvInternationalLicenseHistory.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicenseHistory.Columns[5].Width = 80;
            }
            lblInternationalLIcensesCount.Text = "#Records : "+ dgvInternationalLicenseHistory.Rows.Count.ToString();
        }

        private void _ApplyCleanGridViewStyle(DataGridView dgvType)
        {

            dgvType.EnableHeadersVisualStyles = true;
            dgvType.BackgroundColor = Color.White;
            dgvType.BorderStyle = BorderStyle.Fixed3D;
            dgvType.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvType.GridColor = Color.FromArgb(224, 224, 224);
            dgvType.AllowUserToAddRows = false;


            dgvType.ColumnHeadersHeight = 30;
            dgvType.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvType.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvType.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvType.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvType.RowTemplate.Height = 20;
            dgvType.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvType.DefaultCellStyle.BackColor = Color.White;
            dgvType.DefaultCellStyle.ForeColor = Color.Black;
            dgvType.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvType.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvType.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvType.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvType.RowHeadersVisible = false;
            dgvType.AllowUserToResizeRows = false;
            dgvType.AllowUserToResizeColumns = true;
            dgvType.ScrollBars = ScrollBars.Both;
        }

        private void dgvLocalLicenseHistory_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLocalLicenseHistory.ClearSelection();

                dgvLocalLicenseHistory.Rows[e.RowIndex].Selected = true;

                dgvLocalLicenseHistory.CurrentCell = dgvLocalLicenseHistory.Rows[e.RowIndex].Cells[0];
            }
        }

        private void dgvInternationalLicenseHistory_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvInternationalLicenseHistory.ClearSelection();

                dgvInternationalLicenseHistory.Rows[e.RowIndex].Selected = true;

                dgvInternationalLicenseHistory.CurrentCell = dgvInternationalLicenseHistory.Rows[e.RowIndex].Cells[0];
            }
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmShowLocalDrivingLicenseInfo((int)dgvLocalLicenseHistory.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void Clrear()
        {
            _dtDriverLocalLicensesHistory.Clear();
            _dtDriverInternationalLicensesHistory.Clear();
        }

        private void ctrlDriverLicenses_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmInternationalLicense_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
