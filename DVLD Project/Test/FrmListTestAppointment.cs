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
    public partial class FrmListTestAppointment : Form
    {

        private clsTestAppointment _TestAppointment;
        private DataTable _dtLicenseTestAppointments;
        clsTestType.enTestType _TestTypeMode = clsTestType.enTestType.Vision;
        int _LocalDrivingLicenseApplicationID = -1;

        public FrmListTestAppointment(int LocalDrivingLicenseApplicationID , clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestTypeMode = TestType;
        }

        private void FrmListTestAppointment_Load(object sender, EventArgs e)
        {
            _ApplyCleanGridViewStyle();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLoacalDrivingAppID(_LocalDrivingLicenseApplicationID);
           _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, (int)_TestTypeMode);
           // _dtLicenseTestAppointments = clsTestAppointment.GetAllTestAppointments();

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecords.Text = "Records : " + dgvLicenseTestAppointments.Rows.Count.ToString();

            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {

                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 120;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 290;

                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 180;

                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 180;

            

            }
        }

        private void _ApplyCleanGridViewStyle()
        {

            dgvLicenseTestAppointments.EnableHeadersVisualStyles = true;
            dgvLicenseTestAppointments.BackgroundColor = Color.White;
            dgvLicenseTestAppointments.BorderStyle = BorderStyle.Fixed3D;
            dgvLicenseTestAppointments.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvLicenseTestAppointments.GridColor = Color.FromArgb(224, 224, 224);
            dgvLicenseTestAppointments.AllowUserToAddRows = false;


            dgvLicenseTestAppointments.ColumnHeadersHeight = 30;
            dgvLicenseTestAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLicenseTestAppointments.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvLicenseTestAppointments.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvLicenseTestAppointments.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvLicenseTestAppointments.RowTemplate.Height = 30;
            dgvLicenseTestAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLicenseTestAppointments.DefaultCellStyle.BackColor = Color.White;
            dgvLicenseTestAppointments.DefaultCellStyle.ForeColor = Color.Black;
            dgvLicenseTestAppointments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvLicenseTestAppointments.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLicenseTestAppointments.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvLicenseTestAppointments.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvLicenseTestAppointments.RowHeadersVisible = false;
            dgvLicenseTestAppointments.AllowUserToResizeRows = false;
            dgvLicenseTestAppointments.AllowUserToResizeColumns = true;
            dgvLicenseTestAppointments.ScrollBars = ScrollBars.Both;
        }

        private void dgvTestType_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLicenseTestAppointments.ClearSelection();

                dgvLicenseTestAppointments.Rows[e.RowIndex].Selected = true;

                dgvLicenseTestAppointments.CurrentCell = dgvLicenseTestAppointments.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(_LocalDrivingLicenseApplicationID);
            //check if he has an active appointment if yes prevent him if no allow.
            bool IsNotLoked = clsTestAppointment.IsThereAnActiveAppointment(_LocalDrivingLicenseApplicationID, (int)_TestTypeMode);
            if (IsNotLoked)
            {
                MessageBox.Show("Person already have an active appointment for this test,you can not add new appointment", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //   if (clsLocalDrivingLicenseApplication.G)
            if (LocalDrivingLicenseApplication.PersonInfo == null)
            {
                MessageBox.Show("Person info not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = clsTest.GetLastTestperPersonAndLicenseClass(LocalDrivingLicenseApplication.PersonInfo.PersonID, LocalDrivingLicenseApplication, LocalDrivingLicenseApplication.LicenseClassID, _TestTypeMode);
            if (LastTest == null)
            {
                FrmScheduleTest frm1 = new FrmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeMode);
                frm1.ShowDialog();
                FrmListTestAppointment_Load(null, null);
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed the test before, you can only retake failed test.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

    

            FrmScheduleTest frm2 = new FrmScheduleTest(LastTest.TestAppointmentInfo.LocalDrivinglicensApplicationID, _TestTypeMode);
            frm2.ShowDialog();
            FrmListTestAppointment_Load(null, null);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            FrmScheduleTest frm = new FrmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeMode, TestAppointmentID);
            frm.ShowDialog();
            FrmListTestAppointment_Load(null, null);
        }

        private void reTakeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            Form frm = new FrmTakeTest(TestAppointmentID, _TestTypeMode);
            frm.ShowDialog();
            FrmListTestAppointment_Load(null, null);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
