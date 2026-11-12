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
using System.Drawing.Imaging;
using System.IO;

namespace DVLD_Project
{
    public partial class ctrlShowPersonCard : UserControl
    {
        private clsPerson _Person;
        private int _PersonID;
        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }

        public ctrlShowPersonCard()
        {
            InitializeComponent();
        }

        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {

        }

        public void LoadPersonInfo(int PersonId)
        {
            _PersonID = PersonId;
            _Person = clsPerson.Find(PersonId);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person found With PersonId " + PersonId.ToString() + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfoToControls();

        }

        public void LoadPersonInfo(string NationalNo)
        {

            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person found With NationalNo " + NationalNo.ToString() + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfoToControls();

        }

        private void _LoadPeraonImage()
        {
            if (_Person.PersonGender == 0)
                picPersonalPhoto.Image = Resources.DefaultMaleAvatar;
            else
                picPersonalPhoto.Image = Resources.DefaultFemaleAvatar;

            string ImagePath = _Person.ImagePath;
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    picPersonalPhoto.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this Image = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void _FillPersonInfoToControls()
        {
           
            lblPersonId.Text = _Person.PersonID.ToString();
            lblFullName.Text = _Person.FullName;
            lblNationalNo.Text = _Person.NationalID;
            lblEmail.Text = _Person.Email;
            lblPhone.Text = _Person.Phone;
            lblAddress.Text = _Person.Address;
            lblDataOfBirth.Text = _Person.DateOfBirth.ToString("yyyy-MM-dd");
            lblCountry.Text = _Person.CountryInfo.CountryName;
            lblPhone.Text = _Person.Phone;
            lblGender.Text = _Person.PersonGender == 0 ? "Male" : "Female";



            _LoadPeraonImage();

        }

        public void ResetPersonInfo()
        {
            _Person = null;
            _PersonID = -1;
            lblPersonId.Text = "[????]";
            lblFullName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblEmail.Text = "[????]";
            lblPhone.Text = "[????]";
            lblAddress.Text = "[????]";
            lblDataOfBirth.Text = "[????]";
            lblCountry.Text = "[????]";
            picPersonalPhoto.Image = Resources.DefaultImage1;
        }

        private void lkEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new FrmAddUpdatePerson(PersonID);
            frm.ShowDialog();
            LoadPersonInfo(PersonID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }
    }
}
