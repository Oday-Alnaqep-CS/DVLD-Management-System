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
    public partial class FrmShowLocalDrivingLicenseApplication : Form
    {
        private enum enTypeOfTest { eVision = 0, eWritten = 1, eStreet = 2, DoneTest = 3 };

        private const string New = "New";
        private const string Cancel = "Cancel";
        private const string Completed = "Completed";

        static public DataTable _dtAllLocalDrivingLicenseApplications;
        public FrmShowLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void FrmShowLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;

            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLocalDrivingApplications.DataSource = _dtAllLocalDrivingLicenseApplications;
            lbRecord.Text = dgvLocalDrivingApplications.Rows.Count.ToString();

            if (dgvLocalDrivingApplications.Rows.Count > 0)
            {
                dgvLocalDrivingApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingApplications.Columns[0].Width = 100;

                dgvLocalDrivingApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingApplications.Columns[1].Width = 270;

                dgvLocalDrivingApplications.Columns[2].HeaderText = "National No";
                dgvLocalDrivingApplications.Columns[2].Width = 150;

                dgvLocalDrivingApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingApplications.Columns[3].Width = 360;

                dgvLocalDrivingApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingApplications.Columns[4].Width = 180;

                dgvLocalDrivingApplications.Columns[5].HeaderText = "Passed Test";
                dgvLocalDrivingApplications.Columns[5].Width = 150;

                dgvLocalDrivingApplications.Columns[6].HeaderText = "Status";
                dgvLocalDrivingApplications.Columns[6].Width = 110;
            }
            }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None" && cbFilterBy.Text != "Status");
            cbStatus.Visible = (cbFilterBy.Text == "Status");
            txtFilterValue.Clear();
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string ColumnFilter = string.Empty;

            switch (cbFilterBy.Text.Trim())
            {
                case "L.D.L.AppID":
                    ColumnFilter = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No":
                    ColumnFilter = "NationalNo";
                    break;

                case "Full Name":
                    ColumnFilter = "FullName";
                    break;
            }

            if (cbFilterBy.Text == "None" || string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                txtFilterValue.Focus();
                return;
            }

            if (cbFilterBy.Text == "L.D.L.AppID")
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format($"{ColumnFilter}={txtFilterValue.Text.Trim()}");
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format($"{ColumnFilter} like '{txtFilterValue.Text.Trim()}%'");

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format($"{cbFilterBy.Text.Trim()} like '{cbStatus.Text.Trim()}%'");

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            Form frm = new FrmLAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            FrmShowLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // Form frm = new Frm((int)dgvLocalDrivingApplications.CurrentRow.Cells[0].Value);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void sechedulMenueItemStrip_Click(object sender, EventArgs e)
        {

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
