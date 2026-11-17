using DVLD_Buisness;
using FontAwesome.Sharp;
using Guna.UI2.WinForms;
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
    public partial class FrmAddUpdateUser : Form
    {

        public enum enMode { AddNew = 0 , Update = 1};
        public enMode _Mode;
        private int _UserID ;
        private clsUser _User;

        public FrmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public FrmAddUpdateUser(int UserID)
        {
           
            InitializeComponent();
            _Mode = enMode.Update;
            _UserID = UserID;
            
        }

        private void _ResetdefaultValue()
        {
            if (_Mode == enMode.AddNew)
            {
                lblAddEditUser.Text = "Add New User";
                this.Text = "Add New User";

                tpLoginInfo.Enabled = false;
                ctrlPersonCardWithFilter1.FilterFocus();

            }
            else
            {
                lblAddEditUser.Text = "Update User";
                this.Text = "Update User";

                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _LoadtData()
        {
            _User = clsUser.FindUserByUserID(_UserID);

            if (_User == null)
            {
                MessageBox.Show("No User with ID : " + _UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCardWithFilter1.FilterEnabled = false;  

            lblUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            CheckIsActive.Checked = _User.IsActive;
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);

            txtUserName.Focus();
        }

        private void FrmAddUpdateUser_Load(object sender, EventArgs e)
        {

            _ResetdefaultValue();
            if (_Mode == enMode.Update)

                _LoadtData();

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Please Enter Username!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Please Enter Password!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Please Enter Confirm Password!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, null);
            }
        }

        private void txtInputComfirmPassword(object sender, EventArgs e)
        {

            if (txtConfirmPassword.Text != txtPassword.Text)
            {
              //  txtConfirmPassword.IconLeft = IconChar.Lock.ToBitmap(Color.Red);
                txtConfirmPassword.BorderColor = Color.Red;
                txtConfirmPassword.FocusedState.BorderColor = Color.Red;
                errorProvider1.SetError(txtConfirmPassword, "Password and confirmation do not match!");
            }
            else
            {
                //txtConfirmPassword.IconLeft = IconChar.Lock.ToBitmap(Color.FromArgb(68, 88, 150));
                txtConfirmPassword.BorderColor = Color.FromArgb(94, 148, 255);
                txtConfirmPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
                errorProvider1.SetError(txtConfirmPassword, string.Empty);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
           


            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcUserInfo.SelectedTab = tpLoginInfo;
                txtUserName.Focus();  
                return;
            }

            if (ctrlPersonCardWithFilter1.PersonID != -1)
            {
                if (clsUser.IsUserExistForPersonID(ctrlPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("Selected person has a user, choose another one", "Selected Panother Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ctrlPersonCardWithFilter1.FilterFocus();
                }
                else
                {
                    btnSave.Enabled = true;
                    tpLoginInfo.Enabled = true;
                    tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                    txtUserName.Focus();
                }
            }
            else
            {
                MessageBox.Show("Please Selected Person", "Selected a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! , put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            if (_Mode == enMode.AddNew)
                _User = new clsUser();

            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();
            _User.IsActive = CheckIsActive.Checked;

            if (_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();
                _Mode = enMode.Update;
                lblAddEditUser.Text = "Update User";
                this.Text = "Update User";

                MessageBox.Show("Data Saved Successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved Successfully!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
