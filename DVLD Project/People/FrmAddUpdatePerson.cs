using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Buisness;
using FontAwesome.Sharp;
using System.IO;
#pragma warning disable 


namespace DVLD_Project
{
    public partial class FrmAddUpdatePerson : Form
    {

        public delegate void DataBackEventHandler(object sender, int personId);
        public event DataBackEventHandler DataBack;
       // public event Action Refresh;
        public enum enMode
        {
            AddNew = 1,
            Update = 2
        }

        public enMode _Mode;
        private int _personId;
        clsPerson _Person;

        public FrmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        
        public FrmAddUpdatePerson(int personId)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _personId = personId;
        }

        private void _ResetDevaultValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lbAddEditPerson.Text = "Add New Person";
                _Person = new clsPerson();

            }
            else
            {
                lbAddEditPerson.Text = "Update Person";
            }

            if (rbMale.Checked)

                picPersonalPhoto.Image = Properties.Resources.DefaultMaleAvatar;
            else
                picPersonalPhoto.Image = Properties.Resources.DefaultFemaleAvatar;

            lkRemove.Visible = (picPersonalPhoto.Image != null);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            cmbCountries.SelectedIndex = cmbCountries.FindString("Yemen");

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtEmail.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtNationalNo.Text = "";
        }

        private void _FillCountriesInComboBox()
        {

            cmbCountries.DataSource = clsCountry.GetAllCountries();
            cmbCountries.DisplayMember = "CountryName";
            cmbCountries.ValueMember = "CountryID";
        }

        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != picPersonalPhoto.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                         if (File.Exists(_Person.ImagePath))
                        {
                            File.Delete(_Person.ImagePath);
                        }
                    }
                    catch (Exception ex)
                    {
                          MessageBox.Show("Could not delete old image: " + ex.Message);
                    }
                }

                if (picPersonalPhoto.ImageLocation != null)
                {
                    string SourceFile = picPersonalPhoto.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceFile))
                    {
                        picPersonalPhoto.ImageLocation = SourceFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;
        }

        private void _LoadData()
        {

            _FillCountriesInComboBox();

            _Person = clsPerson.Find(_personId);
            if (_Person == null)
            {
                MessageBox.Show("No Peraon With ID : " + _personId.ToString(), "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblPersonID.Text = _Person.PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhoneNumber.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            txtNationalNo.Text = _Person.NationalID;

            dtpDateOfBirth.Value = _Person.DateOfBirth;


            
            cmbCountries.SelectedIndex = cmbCountries.FindString(_Person.CountryInfo.CountryName);
            if (_Person.PersonGender == 0)
            {
                rbMale.Checked = true;
                picPersonalPhoto.Image = Properties.Resources.DefaultMaleAvatar;
            }
            else
            {
                rbFemale.Checked = true;
                picPersonalPhoto.Image = Properties.Resources.DefaultFemaleAvatar; 
            }

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) && System.IO.File.Exists(_Person.ImagePath))
            {
                picPersonalPhoto.ImageLocation = _Person.ImagePath;
                lkRemove.Visible = true;
            }
            else
            {
                picPersonalPhoto.ImageLocation = null;
                lkRemove.Visible = false;
            }
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
           

            _ResetDevaultValues();

            if (_Mode == enMode.Update)
                _LoadData();

        }

        private void lkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.InitialDirectory = "C:\\My Projects - Apps\\DVLD Project\\DVLD Project\\Resources";
            openFileDialog1.Title = "Add Personal Photo";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;
                picPersonalPhoto.Load(filePath);
                lkRemove.Visible = true;
            }
        }

        private void lkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            picPersonalPhoto.Image = null;

            if(rbMale.Checked)
            {
                picPersonalPhoto.Image = Properties.Resources.DefaultMaleAvatar;
            }
            else
            {
                picPersonalPhoto.Image = Properties.Resources.DefaultFemaleAvatar;
            }

            lkRemove.Visible = false;
        }

        private void rbMale_Click(object sender, EventArgs e)
        {
            if (picPersonalPhoto.ImageLocation == null || picPersonalPhoto.ImageLocation == "")
            {
                picPersonalPhoto.Image = Properties.Resources.DefaultMaleAvatar;
            }
        }

        private void rbFemale_Click(object sender, EventArgs e)
        {
            if (picPersonalPhoto.ImageLocation == null || picPersonalPhoto.ImageLocation == "")
            {
                picPersonalPhoto.Image = Properties.Resources.DefaultFemaleAvatar;
            }
        }

        private bool ValidateChildren()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "Please Enter First Name");
                txtFirstName.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(txtFirstName, "");
            }

            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                errorProvider1.SetError(txtSecondName, "Please Enter Second Name"); 
                txtSecondName.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(txtSecondName, "");
            }

            if (string.IsNullOrWhiteSpace(txtThirdName.Text))
            {
                errorProvider1.SetError(txtThirdName, "Please Enter Third Name");
                txtThirdName.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(txtThirdName, "");
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Please Enter Last Name");
                txtLastName.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(txtLastName, "");
            }

            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                errorProvider1.SetError(txtNationalNo, "Please Enter National ID");
                txtNationalNo.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, "");
            }

            if (cmbCountries.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbCountries, "Please Select Nationality Country");
                cmbCountries.Focus();
                return false;
            }
            else
            {
                errorProvider1.SetError(cmbCountries, "");
            }

            return true;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox textBox = ((TextBox)sender);
            if(string.IsNullOrWhiteSpace(textBox.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBox, "This field is required");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBox, null);
            }
        }

        private void SaveToDB()
        {
            int NationalityCountryID = clsCountry.Find(cmbCountries.Text).CountryID;

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalID = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhoneNumber.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            _Person.PersonGender = (rbMale.Checked) ? clsPerson.enGender.Male : clsPerson.enGender.Female;

            _Person.NationalityCountryID = NationalityCountryID;
            if (picPersonalPhoto.Image != null)
            {
                _Person.ImagePath = picPersonalPhoto.ImageLocation;
            }
            else
            {
                _Person.ImagePath = "";
            }

            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();
                _Mode = enMode.Update;

                MessageBox.Show("Person Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Person.PersonID);
               // Refresh?.Invoke();
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved Successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "Please Enter National ID");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, null);
            }

            if (txtNationalNo.Text.Trim()!= _Person.NationalID && clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This National ID Already Exists for Another Person");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, null);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text == "")
            {
                return;
            }

            if (!clsValidatoin.IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Error this format was not found");
                e.Cancel = true;
              
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, null);
            }
        }

        private void txtEmail_Validated(object sender, EventArgs e)
        {

        }

        private void BtnSave_Click(object sender, EventArgs e)
        {


            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fildes are not valid! please check the form and try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
           
            if (_HandlePersonImage())
            {
                //MessageBox.Show("Handling Image Successfully");
            }
            SaveToDB();

          

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override CreateParams CreateParams


        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        private void txtPhoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNationalNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
