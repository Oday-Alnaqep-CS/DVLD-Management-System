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
using System.Xml.Linq;
using static DVLD_Buisness.clsTestType;

namespace DVLD_Project
{
    public partial class ctrlScheduledTest : UserControl
    {

        private clsTestAppointment _TestAppointment;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public int LocalDrivingLiceseApplicationID = -1;
        private int _TestID = -1;
        public int TestID
        {
            get { return _TestID; }
        }

        private int _TestAppointmentID = -1;
        public int TestAppointmentID
        {
            get { return _TestAppointmentID; }
        }

        private clsTestType.enTestType _TestTypeID;
        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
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

        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValue()
        {
            lblLocalDrivingLicenseApplicationID.Text = "[??]";
            lblDrivingClass.Text = "[??????]";
            lblName.Text = "[??????]";
            lblDate.Text = "[????]";
            lblFees.Text = "[??]";
            lblTestID.Text = "[??]";
            lblTrial.Text = "[????]";
        }

        public void LoadInfo(int AppointmentID)
        {

            _TestAppointment = clsTestAppointment.Find(AppointmentID);

            if (_TestAppointment == null)
            {
                _ResetDefaultValue();
                MessageBox.Show("Test Appointment ID =" + TestAppointmentID.ToString() + " Not Found !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _TestAppointment.TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(_TestAppointment.LocalDrivinglicensApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetDefaultValue();
                MessageBox.Show("L.D.L.App ID =" + _TestAppointment.LocalDrivinglicensApplicationID.ToString() + " Not Found !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            lblDate.Text = _TestAppointment.AppointmentDate.ToString();
            lblLocalDrivingLicenseApplicationID.Text = _TestAppointment.LocalDrivinglicensApplicationID.ToString();
            _TestAppointmentID = TestAppointmentID;
            LocalDrivingLiceseApplicationID = _TestAppointment.LocalDrivinglicensApplicationID;
            _TestID = _TestAppointment.TestID;
            lblName.Text = _LocalDrivingLicenseApplication.PersonFullName;
            lblFees.Text = clsTestType.Find((int)_TestTypeID).Fees.ToString();
            lblTrial.Text = clsLocalDrivingLicenseApplication.TotalTrialsPerTest(LocalDrivingLiceseApplicationID, _TestTypeID).ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;

            lblTestID.Text = _TestID == -1 ? "Not Taken Yet." : _TestID.ToString();



        }

        private void ctrlScheduledTest_Load(object sender, EventArgs e)
        {

        }
    }
}
