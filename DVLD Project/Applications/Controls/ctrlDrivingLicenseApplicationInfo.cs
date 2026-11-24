using BussinseLayer;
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
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID;
        private int _LicenseID;

        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        }

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        private void _ResetLocalDrivingApplicationInfo()
        {
            ctrlApplicationBaiscInfo1.ResetApplicationInfo();
            _LocalDrivingLicenseApplicationID = -1;
            _LicenseID = -1;
            lblDrivingLicenseApplicationID.Text = "[????]";
            lblAppliesForLicense.Text = "[????]";
            lblPassedTest.Text = "[????]";
            lkShowLicenseInfo.Enabled = false;

        }

        private void FillLocalDrivingLicenseApplication()
        {
            _LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();

            _LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            lblDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplicationID.ToString();
            clsLicenseClass licenseClass = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID);
            lblAppliesForLicense.Text = (licenseClass != null) ? licenseClass.ClassName : "[????]";
            lblPassedTest.Text = "2/3";//_LocalDrivingLicenseApplication.GetActiveApplicationIDForLicenseClass();
            ctrlApplicationBaiscInfo1.LoadApplicationInfo(_LocalDrivingLicenseApplication.ApplicationID);

            lkShowLicenseInfo.Enabled = (_LicenseID != -1);
        }

        public void LoadApplicationInfoByLoacalDrivingAppID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingApplicationInfo();
                MessageBox.Show("No Application with ID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillLocalDrivingLicenseApplication();
        }

        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicatioID(ApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingApplicationInfo();
                MessageBox.Show("No Application with ID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillLocalDrivingLicenseApplication();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lkShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new FrmShowLocalDrivingLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void ctrlApplicationBaiscInfo1_Load(object sender, EventArgs e)
        {
        }
    }
}
