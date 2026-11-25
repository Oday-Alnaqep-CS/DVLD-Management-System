using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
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

            _ApplyCleanGridViewStyle();

            cbFilterBy.SelectedIndex = 0;

            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLocalDrivingLicenseApplications.DataSource = _dtAllLocalDrivingLicenseApplications;
            lblRecords.Text = "#Records : " + dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {
                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 100;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 270;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 360;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 180;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Test";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[6].HeaderText = "Status";
                dgvLocalDrivingLicenseApplications.Columns[6].Width = 110;
            }
           

        }

        private void _ApplyCleanGridViewStyle()
        {

            dgvLocalDrivingLicenseApplications.EnableHeadersVisualStyles = true;
            dgvLocalDrivingLicenseApplications.BackgroundColor = Color.White;
            dgvLocalDrivingLicenseApplications.BorderStyle = BorderStyle.Fixed3D;
            dgvLocalDrivingLicenseApplications.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvLocalDrivingLicenseApplications.GridColor = Color.FromArgb(224, 224, 224);
            dgvLocalDrivingLicenseApplications.AllowUserToAddRows = false;


            dgvLocalDrivingLicenseApplications.ColumnHeadersHeight = 30;
            dgvLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLocalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvLocalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvLocalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvLocalDrivingLicenseApplications.RowTemplate.Height = 20;
            dgvLocalDrivingLicenseApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.BackColor = Color.White;
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.ForeColor = Color.Black;
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvLocalDrivingLicenseApplications.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvLocalDrivingLicenseApplications.RowHeadersVisible = false;
            dgvLocalDrivingLicenseApplications.AllowUserToResizeRows = false;
            dgvLocalDrivingLicenseApplications.AllowUserToResizeColumns = true;
            dgvLocalDrivingLicenseApplications.ScrollBars = ScrollBars.Both;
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

                default:
                    ColumnFilter = "None";
                    break;
            }

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text) || ColumnFilter == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                 return;
            }

            if (ColumnFilter == "LocalDrivingLicenseApplicationID")
            {
                 if (int.TryParse(txtFilterValue.Text.Trim(), out int appId))
                {
                    _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnFilter, appId);
                }
                else
                {
                    _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "1 = 0";
                }
            }
            else
            {
                 string escapedText = txtFilterValue.Text.Trim().Replace("'", "''");
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", ColumnFilter, escapedText);
            }

            // lblRecords.Text = DataGridView1.Rows.Count.ToString; // تحديث عداد السجلات هنا أيضاً إذا لزم الأمر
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
            Form frm = new FrmLocalDrivinglicenseApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmShowLocalDrivingLicenseApplication_Load(null, null);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmLAddUpdateLocalDrivingLicenseApplication((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmShowLocalDrivingLicenseApplication_Load(null, null);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAppID = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Are you sure you want to delete this Application ?", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.Cancel)
                return;

            clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if (_LocalDrivingLicenseApplication != null)
            {
                if (_LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FrmShowLocalDrivingLicenseApplication_Load(null, null);
                }
                else
                    MessageBox.Show("Could not delete Application, other data depend on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure, do you want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.SetCancel())
                {
                    MessageBox.Show("Application canceled Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FrmShowLocalDrivingLicenseApplication_Load(null, null);
                }
                else
                    MessageBox.Show("Application did not canceled,because there is data depend on it.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmIssueDriverLicenseForTheFirstTime((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmShowLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

          
            clsLocalDrivingLicenseApplication localApp =clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(localDrivingLicenseApplicationID);

            if (localApp == null)
            {
                MessageBox.Show("Application not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int licenseID = localApp.GetIssuedLicenseID();

            if (licenseID != -1)
            {
                FrmShowLocalDrivingLicenseInfo frm = new FrmShowLocalDrivingLicenseInfo(licenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found for this Application!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


            //    MessageBox.Show("LIcense ID = " + (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            //    Form frm = new FrmShowLocalDrivingLicenseInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            //    frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localApp = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(localDrivingLicenseApplicationID);

            if (localApp == null)
            {
                MessageBox.Show("Application not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsLicense license = clsLicense.FindByApplicationID(localApp.ApplicationID);

            if (license == null || license.DriverInfo == null)
            {
                MessageBox.Show("No license found for this application!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form frm = new FrmShowPersonLicenseHistory(license.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void dgvLocalDrivingLicenseApplications_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLocalDrivingLicenseApplications.ClearSelection();

                dgvLocalDrivingLicenseApplications.Rows[e.RowIndex].Selected = true;

                dgvLocalDrivingLicenseApplications.CurrentCell = dgvLocalDrivingLicenseApplications.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void cmsApplication(object sender, CancelEventArgs e)
        {
            if (dgvLocalDrivingLicenseApplications.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicensApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicensApplication == null)
            {
                e.Cancel = true;
                return;
            }

            int TotalPassedTests = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;

            bool IsLicenseExists = clsLicense.IsLicenseExistsByPerosnID(LocalDrivingLicensApplication.ApplicatPersonID, LocalDrivingLicensApplication.LicenseClassID);  

            bool IsNew = (LocalDrivingLicensApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (!IsLicenseExists && TotalPassedTests == 3);

            showLicenseToolStripMenuItem.Enabled = IsLicenseExists;

            editToolStripMenuItem.Enabled = IsNew && !IsLicenseExists;
            cancelApplicationToolStripMenuItem.Enabled = IsNew && !IsLicenseExists;
            deleteApplicationToolStripMenuItem.Enabled = IsNew && !IsLicenseExists;

            bool IsPassedVisionTest = LocalDrivingLicensApplication.DoesPassTestType(clsTestType.enTestType.Vision);
            bool IsPassedWrittenTest = LocalDrivingLicensApplication.DoesPassTestType(clsTestType.enTestType.Written);
            bool IsPassedStreetTest = LocalDrivingLicensApplication.DoesPassTestType(clsTestType.enTestType.Street);

            bool CanScheduleTests = IsNew && !IsLicenseExists && (TotalPassedTests < 3);

            sechduleTestsToolStripMenuItem.Enabled = CanScheduleTests;
            sechedulMenueItemStrip.Enabled = CanScheduleTests;

            visionTestToolStripMenuItem.Enabled = CanScheduleTests && !IsPassedVisionTest;
            writtenTestToolStripMenuItem.Enabled = CanScheduleTests && IsPassedVisionTest && !IsPassedWrittenTest;
            streetTestToolStripMenuItem.Enabled = CanScheduleTests && IsPassedVisionTest && IsPassedWrittenTest && !IsPassedStreetTest;
        }

        private void _SechedulTest(clsTestType.enTestType TestType)
        {
            Form frm = new FrmListTestAppointment((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, TestType);
            frm.ShowDialog();
            FrmShowLocalDrivingLicenseApplication_Load(null, null);
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
              _SechedulTest(clsTestType.enTestType.Vision);
        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SechedulTest(clsTestType.enTestType.Written);
        }

        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SechedulTest(clsTestType.enTestType.Street);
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
