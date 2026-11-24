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
    public partial class FrmRenewLocalDrivingLicenseApplication : Form
    {

       private decimal ApplicationFees = 0;
       private decimal _LicenseFees = 0;
        private int _SelectedLicenseID = -1;
        private int _RenewedLicenseID = -1;


        public FrmRenewLocalDrivingLicenseApplication()
        {

            InitializeComponent();

            Size targetSize = new Size(1012, 990);
        }

        private void RenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            if (ClsGlobal.CurrentUser != null)
                lbCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
            lbIssueDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RenemDrivingLicense).Fees;
            lbApplicationFees.Text = ApplicationFees.ToString();
        }

        private void _ResetDefaultValue()
        {
            _LicenseFees = 0;
            _SelectedLicenseID = -1;
            _RenewedLicenseID = -1;

            btnRenew.Enabled = false;
            lkShowLicenseHistory.Enabled = false;
            lkShowLicenseInfo.Enabled = false;

            lbExpirationDate.Text = "[??/??/????]";
            lbLicenseFees.Text = "[$$$]";
            lbRenewedLicenseID.Text = "[???]";
            lbRLApplicationID.Text = "[???]";
            lbTotalFees.Text = "[$$$]";
            lbOldLLicenseID.Text = "[???]";
            tbNotes.Clear();

        }

        private bool IsMatchRules()
        {

            if (!ctrlShowLicenseInfoWithFilter1.license.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expired,it will expire on " + ctrlShowLicenseInfoWithFilter1.license.ExpirationDate.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!clsLicense.IsActiveLicense(_SelectedLicenseID))
            {
                MessageBox.Show("Selected License is not active, choose another one", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LoadApplicationInfo()
        {
            clsLicense license = clsLicense.Find(_SelectedLicenseID);
            if (license == null || license.LicenseClassInfo == null)
            {
                _ResetDefaultValue();
                return;
            }

            _LicenseFees = license.LicenseClassInfo.ClassFees;

            lbExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(license.LicenseClassInfo.DefaultValidityLength));
            lbLicenseFees.Text = _LicenseFees.ToString();
            lbRenewedLicenseID.Text = "[???]";
            lbRLApplicationID.Text = "[???]";
            lbTotalFees.Text = (ApplicationFees + _LicenseFees).ToString();
            lbOldLLicenseID.Text = _SelectedLicenseID.ToString();
            tbNotes.Text = license.Notes;

            btnRenew.Enabled = IsMatchRules();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {

            clsLicense currentLicense = ctrlShowLicenseInfoWithFilter1.license;
            if (_SelectedLicenseID == -1 || currentLicense == null || !btnRenew.Enabled)
                return;

            if (MessageBox.Show("Are you sure you want to renew this license ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            int userId = ClsGlobal.CurrentUser != null ? ClsGlobal.CurrentUser.UserID : -1;
            clsLicense newLicense = currentLicense.RenewLicense(tbNotes.Text.Trim(), userId);

            if (newLicense == null)
            {
                MessageBox.Show("Error : Data did not save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _RenewedLicenseID = newLicense.LicenseID;
            lbRLApplicationID.Text = newLicense.ApplicationID.ToString();
            lbRenewedLicenseID.Text = _RenewedLicenseID.ToString();

            btnRenew.Enabled = false;
            lkShowLicenseInfo.Enabled = true;

            MessageBox.Show("License Renewed Successfully with ID=" + newLicense.LicenseID.ToString(), "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FrmRenewLocalDrivingLicenseApplication_Shown(object sender, EventArgs e)
        {
            ctrlShowLicenseInfoWithFilter1.FocusOnTbFilter();
        }

        private void ctrlShowLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;
            _RenewedLicenseID = -1;

            lkShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);

            lkShowLicenseInfo.Enabled = false;

            if (_SelectedLicenseID == -1)
            {
                _ResetDefaultValue();
                return;
            }

            LoadApplicationInfo();
        }

        private void lkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_SelectedLicenseID == -1)
                return;

            clsLicense license = clsLicense.Find(_SelectedLicenseID);
            if (license != null)
            {
                Form frm = new FrmShowPersonLicenseHistory(_SelectedLicenseID);
                frm.ShowDialog();
            }
        }

        private void lkShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_RenewedLicenseID == -1)
                return;

            Form frm = new FrmShowLocalDrivingLicenseInfo(_RenewedLicenseID);
            frm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
