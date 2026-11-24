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
    public partial class FrmDetainedLicenseApplication : Form
    {
        private int _LicenseID = -1;
        private clsLicense _License;

        public FrmDetainedLicenseApplication()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValue()
        {
            lkShowLicenseInfo.Enabled = false;
            lblCreatedBy.Text = "[????]";
            lblLicenseID.Text = "[???]";
            lblDetainDate.Text = "[??/??/????]";
            lblDetainID.Text = "[???]";
        }

        private bool _IsMatchRules()
        {
            if (!clsLicense.IsActiveLicense(_LicenseID))
            {
                MessageBox.Show("Selected License is not active , select an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (clsDetainedLicense.IsLicenseDetained(_LicenseID))
            {
                MessageBox.Show("Selected License is already detain , choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void _SetValuesOfDetainInfo()
        {
            lblLicenseID.Text = _LicenseID.ToString();


            if (_IsMatchRules())
                btnDetain.Enabled = true;
            else
                btnDetain.Enabled = false;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to detain this license ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;

            int DetainID = ctrlShowLicenseInfoWithFilter1.license.Detain(Convert.ToDecimal(tbFineFees.Text.Trim()), ClsGlobal.CurrentUser.UserID);

            if (DetainID == -1)
            {
                MessageBox.Show("Detaind did not save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lkShowLicenseInfo.Enabled = true;
            lblDetainID.Text = DetainID.ToString();
            btnDetain.Enabled = false;

            MessageBox.Show("License Detaind Successfully with ID=" + DetainID.ToString(), "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void ctrlShowLicenseInfoWithFilter1_onLicenseSelected(int obj)
        {
            _LicenseID = obj;
            _License = clsLicense.Find(_LicenseID);
            lkShowLicenseHistory.Enabled = (_LicenseID != -1);

            if (_LicenseID == -1)
            {
                _ResetDefaultValue();
                return;
            }

            _SetValuesOfDetainInfo();
        }

        private void tbFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void FrmDetainedLicenseApplication_Shown(object sender, EventArgs e)
        {
            ctrlShowLicenseInfoWithFilter1.FocusOnTbFilter();
        }

        private void tbFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (tbFineFees.Text == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFineFees, "This field is required!");
            }
            else
                errorProvider1.SetError(tbFineFees, "");
        }

        private void FrmDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            lblCreatedBy.Text = ClsGlobal.CurrentUser.UserName;
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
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
    }
}
