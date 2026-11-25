using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class FrmAddInternationalLicenseApplicaiton : Form
    {
        private int _LicenseID = -1;
        private clsLicense _License;
        public FrmAddInternationalLicenseApplicaiton()
        {
            InitializeComponent();
        }

        public FrmAddInternationalLicenseApplicaiton(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrlShowLicenseInfoWithFilter1.FilterEnable = false;
            ctrlShowLicenseInfoWithFilter1.LoadInfo(LicenseID);

            lkShowLicenseHistory.Enabled = (_LicenseID != -1);

            LoadInternationalLicenseInfo(_LicenseID);

            if (_CanMakeInternationalLicense(_LicenseID))
                btnIssue.Enabled = true;
        }

        private void _ResetDefaultValue()
        {
            btnIssue.Enabled = false;
            lkShowLicenseInfo.Enabled = false;
            lbApplicationDate.Text = "[??/??/????]";
            lbCreatedBy.Text = "[???]";
            lbExpirationDate.Text = "[??/??/????]";
            lblFees.Text = "[???]";
            lblInternationalApplicationID.Text = "[???]";
            lblInternationalLicenseID.Text = "[???]";
            lbIssueDate.Text = "[??/??/????]";
            lblLocalLicenseID.Text = "[???]";
        }

        public void LoadInternationalLicenseInfo(int LicenseID)
        {
            _License = clsLicense.Find(LicenseID);
            if (_License == null)
            {
                _ResetDefaultValue();
                return;
            }

            lbApplicationDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
            lbIssueDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
            lbExpirationDate.Text = DateTime.Now.AddYears(1).ToString("MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
            lbCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
            lblLocalLicenseID.Text = LicenseID.ToString();
            lblFees.Text = Convert.ToDecimal(clsApplicationType.Find(Convert.ToInt32(clsApplication.enApplicationType.NewInternationalLicense)).Fees).ToString();

        }

        private bool _CanMakeInternationalLicense(int LicenseID)
        {
            int InternationalLicenseID = -1;
            lkShowLicenseInfo.Enabled = false;

             if (_License == null)
            {
                btnIssue.Enabled = false;
                _ResetDefaultValue();
                return false;
            }

            int DriverID = _License.DriverInfo.DriverID;
            if ((InternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(DriverID)) !=-1)
            {
                MessageBox.Show("Person already has an active International license with ID = " + InternationalLicenseID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lkShowLicenseInfo.Enabled = true;
                return false;
            }
            if (_License.LicenseClassID != 3)
            {
                MessageBox.Show("Selected license should be Class 3 ,select another one !", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_License.ExpirationDate.CompareTo(DateTime.Now) < 0)
            {
                MessageBox.Show("Selected License should be renew before ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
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
            if (!int.TryParse(lblInternationalLicenseID.Text, out int internationalLicenseID))
            {
                MessageBox.Show("Invalid international license ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsInternationalLicense license = clsInternationalLicense.Find(internationalLicenseID);
            if (license == null)
            {
                MessageBox.Show("No international license found with this ID.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form frm = new FrmShowInternationalDrivingLicenseInfo(license.InternationalLicenseID);
            frm.ShowDialog();
        }

        private void ctrlShowLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            _LicenseID = obj;
            lkShowLicenseHistory.Enabled = (_LicenseID != -1);

            LoadInternationalLicenseInfo(_LicenseID);

            btnIssue.Enabled = _CanMakeInternationalLicense(_LicenseID);
        }

        private void FrmAddInternationalLicenseApplicaiton_Shown(object sender, EventArgs e)
        {
            ctrlShowLicenseInfoWithFilter1.FocusOnTbFilter();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (_License == null || !_CanMakeInternationalLicense(_LicenseID))
                return;

            if (MessageBox.Show("Are you sure you want to issue the license ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            clsInternationalLicense _InternationalLicense = new clsInternationalLicense();

            _InternationalLicense.CreatedByUser = ClsGlobal.CurrentUser.UserID;
            _InternationalLicense.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            _InternationalLicense.ApplicatPersonID = _License.DriverInfo.PersonInfo.PersonID;

            _InternationalLicense.CreatedByUserID = ClsGlobal.CurrentUser.UserID;
            _InternationalLicense.DriverID = _License.DriverID;
            _InternationalLicense.IssueDate = DateTime.Now;
            _InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            _InternationalLicense.IsActive = true;
            _InternationalLicense.IssuedUsingLocalLicenseID = _LicenseID;

            if (_InternationalLicense.Save())
            {
                lkShowLicenseInfo.Enabled = true;
                lblInternationalApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
                lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
                MessageBox.Show("International License issued Successfully with ID = " + _InternationalLicense.InternationalLicenseID.ToString(), "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnIssue.Enabled = false;
            }
            else
                MessageBox.Show("Data did not Save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

           
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmAddInternationalLicenseApplicaiton_Load(object sender, EventArgs e)
        {

        }
    }
}
