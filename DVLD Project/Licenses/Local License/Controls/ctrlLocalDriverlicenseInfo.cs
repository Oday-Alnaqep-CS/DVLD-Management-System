using BussinseLayer;
using Course19;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class ctrlLocalDriverlicenseInfo : UserControl
    {
        private clsLicense _License;
        private int _LicenseID;
        public bool IsFound = false;

        public clsLicense License
        {
            get { return _License; }
        }

        public int LicenseID
        {
            get { return _LicenseID; }
        }


        public ctrlLocalDriverlicenseInfo()
        {
            InitializeComponent();
        }

        private void _ResetDefault()
        {
            lbClass.Text = "[???]";
            lbName.Text = "[???]";
            lbID.Text = "[???]";
            lbIsActive.Text = "[???]";
            lbIsDtaind.Text = "[???]";
            lbGendor.Text = "[???]";
            lbIssueDate.Text = "[???]";
            lbNationalNo.Text = "[???]";
            lbDateOfBirth.Text = "[???]";
            lbDriverID.Text = "[???]";
            lbExpirationDate.Text = "[???]";
            picPerson.Image = Properties.Resources.DefaultMaleAvatar;
        }
        private void _PerformImage()
        {
            if (_License.DriverInfo.PersonInfo.PersonGender == 0)
            {
                picGendor.Image = Properties.Resources.Man_32___Copy__2_;
                picPerson.Image = Properties.Resources.DefaultMaleAvatar;
            }
            else
            {
                picGendor.Image = Properties.Resources.Woman_32;
                picPerson.Image = Properties.Resources.DefaultFemaleAvatar;
            }


            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != string.Empty)
            {
                if (File.Exists(ImagePath))
                {
                    picPerson.Load(ImagePath);
                }
                else
                    MessageBox.Show("Error : Not Found Image with path : " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        public void LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;

            _License = clsLicense.Find(LicenseID);
            if (_License == null)
            {
                _LicenseID = -1;
                _ResetDefault();
                MessageBox.Show("license with license ID : " + LicenseID.ToString() + " not found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            lbID.Text = LicenseID.ToString();
            lbDriverID.Text = _License.DriverID.ToString();
            lbClass.Text = clsLicenseClass.Find(_License.LicenseClassID).ClassName;
            lbDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lbNationalNo.Text = _License.DriverInfo.PersonInfo.NationalID;
            lbName.Text = _License.DriverInfo.PersonInfo.FullName;
            lbIsActive.Text = _License.IsActive ? "Yes" : "No";
            lbIsDtaind.Text = /*(clsDetaind.IsLicenseDetaind(_RenewedLicenseID)) ? */"Yes";//: "No";
            lbIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
            lbExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lbIssueReason.Text = _License.IssueReasonText;
            lbNotes.Text = (_License.Notes == string.Empty) ? "No Notes" : _License.Notes;
            lbGendor.Text = (_License.DriverInfo.PersonInfo.PersonGender == 0) ? "Male" : "Femal";

            _PerformImage();



        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
