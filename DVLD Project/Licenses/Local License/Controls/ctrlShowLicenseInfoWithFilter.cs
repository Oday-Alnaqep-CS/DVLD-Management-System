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
    public partial class ctrlShowLicenseInfoWithFilter : UserControl
    {

        public event Action<int> onLicenseSelected;
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> Handle = onLicenseSelected;
            if (Handle != null)
                Handle(LicenseID);
        }
        public bool FilterEnable
        {
            set { gbFilter.Enabled = value; }
            get { return gbFilter.Enabled; }
        }
        public clsLicense license
        {
            get { return ctrlDriverlicenseInfo1.License; }
        }

        public int PersonID
        {
            get { return Convert.ToInt32(tbFilter.Text); }
        }
        public ctrlShowLicenseInfoWithFilter()
        {
            InitializeComponent();
        }
        private void tbFilter_Validating(object sender, CancelEventArgs e)
        {
            if (tbFilter.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(tbFilter, "This Field is required!");
            }
            else
                errorProvider1.SetError(tbFilter, "");
        }
        private void tbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);

            if (e.KeyChar == (char)13)
                btnFind.PerformClick();

        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid,put mouse over the red icon(s) to see the error! ", "Validating Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tbFilter.Text.Trim(), out int licenseId))
            {
                string rawText = tbFilter.Text;
                System.Diagnostics.Debug.WriteLine($"Text='{rawText}', Length={rawText.Length}, Trim='{rawText.Trim()}'");

                MessageBox.Show("Please enter a valid numeric License ID.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFilter.Focus();
                return;
            }

            ctrlDriverlicenseInfo1.LoadLicenseInfo(licenseId);
             if (onLicenseSelected != null && FilterEnable)
                onLicenseSelected(ctrlDriverlicenseInfo1.LicenseID);
            tbFilter.Focus();
        }
        public void FocusOnTbFilter()
        {
            tbFilter.Focus();
        }
        public void LoadInfo(int LicenseID)
        {
            tbFilter.Text = LicenseID.ToString();
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid,put mouse over the red icon(s) to see the error! ", "Validating Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ctrlDriverlicenseInfo1.LoadLicenseInfo(Convert.ToInt32(tbFilter.Text.Trim()));
            if (onLicenseSelected != null && FilterEnable)
                onLicenseSelected(ctrlDriverlicenseInfo1.LicenseID);
            tbFilter.Focus();
        }

        private void ctrlShowLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }
    }
}
