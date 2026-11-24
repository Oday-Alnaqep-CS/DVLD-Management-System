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
using static DVLD_Buisness.clsLicense;

namespace DVLD_Project
{
    public partial class FrmReplaceLostOrDamageLicenseApplication : Form
    {

        private int _LicenseID = -1;
        private clsLicense _License;

        public FrmReplaceLostOrDamageLicenseApplication()
        {
            InitializeComponent();
        }
        private enIssueReason GetIssueReason()
        {
            if (rbDamagedLicense.Checked)
                return enIssueReason.DamagedReplacement;
            else
                return enIssueReason.LostReplacement;
        }

        private int _GetApplicationTypeID()
        {
            if (rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationType.RenemDrivingLicense;
            else
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
        }

        private void _ResetDefaultValues()
        {
            lbApplicationFees.Text = "[???]";
            lbRLApplicationID.Text = "[???]";
            lbOldLLicenseID.Text = "[???]";
            lblApplicationDate.Text = "[??/??/????]";
            lbReplacementLicenseID.Text = "[???]";
            lbCreatedBy.Text = "[????]";

        }

        private void btnIssueRplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to replace this license ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            clsLicense NewLicense = ctrlShowLicenseInfoWithFilter1.license.Replace(GetIssueReason(), ClsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Data did not save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LicenseID = NewLicense.LicenseID;
            btnIssue.Enabled = false;
            lkShowLicenseInfo.Enabled = true;
            lbRLApplicationID.Text = NewLicense.ApplicationID.ToString();
            lbReplacementLicenseID.Text = NewLicense.LicenseID.ToString();
            MessageBox.Show("License Replaced Successfully with ID=" + NewLicense.LicenseID.ToString(), "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ctrlShowLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            lkShowLicenseInfo.Enabled = false;
            lbOldLLicenseID.Text = obj.ToString();
            _LicenseID = obj;

            _License = clsLicense.Find(_LicenseID);
            lkShowLicenseHistory.Enabled = (_LicenseID != -1);

            if (_LicenseID == -1)
            {
                btnIssue.Enabled = false;
                _ResetDefaultValues();
                return;
            }

            if (!clsLicense.IsActiveLicense(_LicenseID))
            {
                btnIssue.Enabled = false;
                MessageBox.Show("Selected license is not active ,choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnIssue.Enabled = true;
        }

        private void rbDamagedLicense_CheckedChanged_1(object sender, EventArgs e)
        {
            lbTypeOFReplacement.Text = "Replacement For Damaged License";
            btnStail.Size = new Size(430, 3);
            this.Text = lbTypeOFReplacement.Text.Trim();
            lbApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).Fees.ToString();

        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lbTypeOFReplacement.Text = "Replacement For Lost License";
            this.Text = lbTypeOFReplacement.Text.Trim();
            lbApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).Fees.ToString();
            btnStail.Size = new Size(370, 3);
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

        private void FrmReplaceLostOrDamageLicenseApplication_Shown(object sender, EventArgs e)
        {
            ctrlShowLicenseInfoWithFilter1.FocusOnTbFilter();
        }

        private void FrmReplaceLostOrDamageLicenseApplication_Load(object sender, EventArgs e)
        {
            rbDamagedLicense.Checked = true;
            lblApplicationDate.Text = DateTime.Now.ToString();
            lbCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
        }
    }
}
