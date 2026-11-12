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
    public partial class FrmChangePassword : Form
    {

        private clsUser _User;
        private int _UserID;
        public FrmChangePassword(int userID)
        {
            InitializeComponent();
            _UserID = userID;
        }
        
        private void _ResetDefaultValues()
        {
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtCurrentPassword.Focus();
        }

        private void FrmChangePassword_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            _User = clsUser.FindUserByUserID(_UserID);
            if(_User == null)
            {

                MessageBox.Show("Could not Find User with ID = " + _UserID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void txtCurrentPassword_TextChanged(object sender, EventArgs e)
        {

            if (txtCurrentPassword.Text != _User.Password)
            {
                //  txtConfirmPassword.IconLeft = IconChar.Lock.ToBitmap(Color.Red);
                txtCurrentPassword.BorderColor = Color.Red;
                txtCurrentPassword.FocusedState.BorderColor = Color.Red;
                errorProvider1.SetError(txtCurrentPassword, "Password and CurrentPassword do not match!");
            }
            else
            {
                //txtConfirmPassword.IconLeft = IconChar.Lock.ToBitmap(Color.FromArgb(68, 88, 150));
                txtCurrentPassword.BorderColor = Color.FromArgb(94, 148, 255);
                txtCurrentPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
                errorProvider1.SetError(txtCurrentPassword, string.Empty);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "Please Enter Password!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNewPassword, null);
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

            if (txtConfirmPassword.Text != txtNewPassword.Text)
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! , put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.Password = txtNewPassword.Text;
            _User.Mode = clsUser.enMode.Update;
            if(_User.Save())
            {

                MessageBox.Show("Changed Password Successfuly!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("An Error , Password did not changed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
