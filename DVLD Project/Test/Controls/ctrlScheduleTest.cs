using DVLD_Buisness;
using DVLD_Project.Properties;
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
    public partial class ctrlScheduleTest : UserControl
    {

        public enum enMode { AddNew = 0, Update = 1}
        public enMode _Mode = enMode.AddNew;
        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedul=1}
        public enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;
        public clsTestType.enTestType _TestTypeID = clsTestType.enTestType.Vision;
        public clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplicaiton;
        public int _LocalDrivingLicenseApplicaitonID = -1;
        public clsTestAppointment _TestAppointment;
        public int _TestAppointmentID = -1;
        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch(_TestTypeID)
                {
                    case clsTestType.enTestType.Street:
                        gbTypeTest.Text = "Street Test";
                        picTypeOfTest.Image = Resources.Street_Test_32;
                        break;

                    case clsTestType.enTestType.Vision:
                        gbTypeTest.Text = "Vision Test";
                        picTypeOfTest.Image = Resources.Vision_512;
                        break;

                    case clsTestType.enTestType.Written:
                        gbTypeTest.Text = "Written Test";
                        picTypeOfTest.Image = Resources.Written_Test_512;
                        break;
                }
            }
        }

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        private void ctrlScheduleTest_Load(object sender, EventArgs e)
        {

        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID , int AppointmentID = -1)
        {
            if (AppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _LocalDrivingLicenseApplicaitonID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = AppointmentID;

            _LocalDrivingLicenseApplicaiton = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplicaiton == null)
            {
                MessageBox.Show("No Local Driving Application!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;

            }

            if (_LocalDrivingLicenseApplicaiton.DoesAttendTestType(_TestTypeID))
            {
                _CreationMode = enCreationMode.RetakeTestSchedul;
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }

            if (_CreationMode == enCreationMode.RetakeTestSchedul)
            {
                clsApplication RetakeApplication = clsApplication.FindApplication(
                    (int)clsApplication.enApplicationType.RetakeTest);
                lblRetakeAppFees.Text = RetakeApplication == null ? "0" : RetakeApplication.PaidFees.ToString();
                gbRetakeTest.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTest.Enabled = false;
                lblTitle.Text = "Schedul Test";
                lblRetakeAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
            }

            lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplicaiton.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplicaiton.LicenseClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplicaiton.PersonFullName;

            lblTrial.Text = _LocalDrivingLicenseApplicaiton.TotalTrialsPerTest(_TestTypeID).ToString();

            if (_Mode == enMode.AddNew)
            {
                _TestAppointment = new clsTestAppointment();
                lblFees.Text = clsTestType.Find((int)_TestTypeID).Fees.ToString();
                dtDate.Value = DateTime.Now;
                lblRTestAppID.Text = "N/A";
            }
            else
            {
                if (!_LoadTestAppointmetDate())
                    return;

            }
            lblTotalFees.Text = (Convert.ToDecimal(lblFees.Text.Trim()) +
                Convert.ToDecimal(lblRetakeAppFees.Text.Trim())).ToString();

            if (!_HandleLockedAppointment())
                return;
            if (!_HandleActiveTestAppointment())
                return;
        }

        private bool _HandleActiveTestAppointment()
        {
            if (_Mode == enMode.AddNew && clsLocalDrivingLicenseApplication.IsTheerAnActiveScheduledTest(_LocalDrivingLicenseApplicaitonID,_TestTypeID))
            {
                lblMessage.Text = "Person already has an active appointment for this test";
                btnSave.Enabled = false;
                return false;
            }
            return true;
        }

        private bool _HandleLockedAppointment()
        {
            if (_TestAppointment == null)
                return false;

            if (_TestAppointment.IsLocked)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Person already sat for the test, appointment Loked";
                btnSave.Enabled = false;
                return false;
            }
            return true;
        }

        private bool _LoadTestAppointmetDate()
        {

            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show("No Appointment with ID !" + _TestAppointmentID , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }

            lblFees.Text = _TestAppointment.PaidFees.ToString();
            dtDate.Value = _TestAppointment.AppointmentDate;
            if (_TestAppointment.RetakeTestApplicationID == -1 ||
                _TestAppointment.RetakeTestAppInfo == null)
            {
                lblRetakeAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
            }
            else
            {
                lblRetakeAppFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTest.Enabled = false;
                lblTitle.Text = "Schedule Retake Test";
                lblRTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();

            }
            return true;
        }

        private bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedul)
            {

                clsApplication Application = new clsApplication();
                Application.ApplicatPersonID = _LocalDrivingLicenseApplicaiton.PersonInfo.PersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.LastStatusDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplication.enApplicationStatus.New;
              //  clsApplication RetakeApplication = clsApplication.FindApplication((int)clsApplication.enApplicationType.RetakeTest);
                clsApplicationType RetakeApplication = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest);
                if (RetakeApplication == null)
                {
                    MessageBox.Show("Retake application type was not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Application.PaidFees = RetakeApplication.Fees;
                Application.CreatedByUser = ClsGlobal.CurrentUser.UserID;
                if (!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Falid Create Application!", "Falid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;

                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            return true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!_HandleRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivinglicensApplicationID = _LocalDrivingLicenseApplicaitonID;
            _TestAppointment.AppointmentDate = dtDate.Value;
            _TestAppointment.PaidFees = Convert.ToDecimal(lblFees.Text.Trim());
            _TestAppointment.CreatedByUserID = ClsGlobal.CurrentUser.UserID;

            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Data is Not Saved Successfully!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void gbTypeTest_Enter(object sender, EventArgs e)
        {

        }
    }
}
