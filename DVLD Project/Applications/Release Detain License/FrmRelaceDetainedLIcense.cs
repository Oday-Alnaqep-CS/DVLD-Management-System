using Course19;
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
    public partial class FrmRelaceDetainedLIcense : Form
    {
        private int _LicenseID = -1;
        private clsLicense _License;
        private decimal ApplicationFees = 0;

        public FrmRelaceDetainedLIcense()
        {
            InitializeComponent();
        }
        public FrmRelaceDetainedLIcense(int LicenseID)
        {
            InitializeComponent();

            InitializeComponent();
            _LicenseID = LicenseID;
            ctrlShowLicenseInfoWithFilter1.FilterEnable = false;
            ctrlShowLicenseInfoWithFilter1.LoadInfo(LicenseID);
            SetValues();

        }

        private void _ResetDefaultValue()
        {
            lkShowLicenseInfo.Enabled = false;
            lblApplicationFees.Text = "[$$$]";
            lblFineFees.Text = "[$$$]";
            lblTotalFees.Text = "[$$$]";
            lblDetainDate.Text = "[??/??/????]";
            lblApplicationID.Text = "[???]";
            lblDetaindID.Text = "[???]";
            lblLicenseID.Text = "[???]";
            lblCreatedBy.Text = "[???]";
        }

        private void SetValues()
        {
            lkShowLicenseHistory.Enabled = (_LicenseID != -1);

            if (_LicenseID == -1)
            {
                lkShowLicenseInfo.Enabled = false;
                _ResetDefaultValue();
                return;
            }
            if (!ctrlShowLicenseInfoWithFilter1.license.IsActive)
            {
                MessageBox.Show("Selected License is not detaind ,choose another one!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!clsDetainedLicense.IsLicenseDetained(_LicenseID))
            {
                MessageBox.Show("Selected License is not detaind ,choose another one!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal FineFees = ctrlShowLicenseInfoWithFilter1.license.DetainedInfo.FineFees;
            lblFineFees.Text = FineFees.ToString();
            lblApplicationFees.Text = Convert.ToString(clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceDetainedDrivingLicense).Fees);
            lblTotalFees.Text = (FineFees + ApplicationFees).ToString();
            lblCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
            lblDetainDate.Text = clsFormat.DateToShort(ctrlShowLicenseInfoWithFilter1.license.DetainedInfo.DetainDate);
            lblCreatedBy.Text = ctrlShowLicenseInfoWithFilter1.license.DetainedInfo.CreatedByUserInfo.UserName.ToString();

            lblApplicationID.Text = "[???]";
            lblDetaindID.Text = ctrlShowLicenseInfoWithFilter1.license.DetainedInfo.DetainID.ToString();
            lblDetaindID.Text = ctrlShowLicenseInfoWithFilter1.license.DetainedInfo.DetainID.ToString();
            lblLicenseID.Text = ctrlShowLicenseInfoWithFilter1.license.LicenseID.ToString();



            btnRelease.Enabled = true;


        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to renew this license ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            int ApplicationID = -1;

            bool IsRelease = ctrlShowLicenseInfoWithFilter1.license.Release(ClsGlobal.CurrentUser.UserID, ref ApplicationID);
            if (IsRelease)
            {
                lkShowLicenseInfo.Enabled = true;
                lblApplicationID.Text = ctrlShowLicenseInfoWithFilter1.license.ApplicationID.ToString();
                btnRelease.Enabled = false;
                MessageBox.Show("Detaind License Released Successfully.", "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("License did not Release", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void ctrlShowLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            _LicenseID = obj;
            _License = clsLicense.Find(_LicenseID);
            SetValues();
        }

        private void lkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            if (_License == null)
            {
                MessageBox.Show("Please select a valid license first.", "No License Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int PersonID = _License.DriverInfo.PersonID;
            Form frm = new FrmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void lkShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new FrmShowLocalDrivingLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmRelaceDetainedLIcense_Load(object sender, EventArgs e)
        {
            ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceDetainedDrivingLicense).Fees;
            lblApplicationFees.Text = ApplicationFees.ToString();
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
        }

        private void FrmRelaceDetainedLIcense_Shown(object sender, EventArgs e)
        {
            ctrlShowLicenseInfoWithFilter1.FocusOnTbFilter();
        }
    }
}
