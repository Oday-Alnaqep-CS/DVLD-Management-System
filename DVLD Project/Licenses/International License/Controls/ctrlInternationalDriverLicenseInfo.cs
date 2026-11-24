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
    public partial class ctrlInternationalDriverLicenseInfo : UserControl
    {
        private clsInternationalLicense _InternationalLicense;
        private clsPerson _Person;

        public ctrlInternationalDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValue()
        {
            lblApplicationID.Text = "[???}";
            lbDateOfBirth.Text = "[???}";
            lbDriverID.Text = "[???}";
            lbExpirationDate.Text = "[???}";
            lbGendor.Text = "[???}";
            lblLicenseID.Text = "[???}";
            lblIntLicenseID.Text = "[???}";
            lbIsActive.Text = "[???}";
            lbIssueDate.Text = "[???}";
            lbName.Text = "[???}";
            lbNationalNo.Text = "[???}";
            picPerson.Image = Properties.Resources.DefaultMaleAvatar;
        }
        public void LoadInternationalLicenseInfo(int InternationalLicenseID)
        {
            _InternationalLicense = clsInternationalLicense.Find(InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                _ResetDefaultValue();
                MessageBox.Show("International License ID = " + InternationalLicenseID + " could not be found.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_InternationalLicense.DriverInfo == null)
            {
                _ResetDefaultValue();
                MessageBox.Show("Driver info could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int PersonID = _InternationalLicense.DriverInfo.PersonID;
            _Person = clsPerson.Find(PersonID);

            if (_Person == null)
            {
                _ResetDefaultValue();
                MessageBox.Show("Person ID = " + PersonID + " could not be found.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lbDriverID.Text = _InternationalLicense.DriverID.ToString();
            lbExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
            lblIntLicenseID.Text = InternationalLicenseID.ToString();
            lbIssueDate.Text = _InternationalLicense.IssueDate.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
            lblLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lbIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";

            lbName.Text = _Person.FullName;
            lbNationalNo.Text = _Person.NationalID;
            lbDateOfBirth.Text = _Person.DateOfBirth.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
            lbGendor.Text = (_Person.PersonGender == 0) ? "Male" : "Female";

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) && System.IO.File.Exists(_Person.ImagePath))
                picPerson.ImageLocation = _Person.ImagePath;
            else
                picPerson.Image = (_Person.PersonGender == 0)
                    ? Properties.Resources.DefaultMaleAvatar
                    : Properties.Resources.DefaultFemaleAvatar;
        }
    }
}
