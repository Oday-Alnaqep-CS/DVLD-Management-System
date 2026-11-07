using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
#pragma warning disable 

namespace DVLD_Project
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
           
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

            string Username = "";
            string Password = "";

            if (ClsGlobal.GetStoredCredential(ref Username, ref Password))
            {
                txtUserName.Text = Username;
                txtPassword.Text = Password;
                CheRememberMe.Checked = true;
            }
            else
            {
                txtUserName.Text = "";
                txtPassword.Text = "";
                CheRememberMe.Checked = false;
            }


            txtPassword.IconRightCursor = Cursors.Hand;

            txtPassword.IconRightClick -= txtPassword_IconRightClick;
            txtPassword.IconRightClick += txtPassword_IconRightClick;

        }

        private void txtUserName_Validating_1(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))

            {


                e.Cancel = true;
                txtUserName.FocusedState.BorderColor = Color.FromArgb(255, 77, 77);
                txtUserName.BorderColor = Color.FromArgb(255, 77, 77);
                errorProvider1.SetError(txtUserName, "Please enter Your username");

            }

            else

            {

                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
                txtUserName.BorderColor = Color.FromArgb(94, 148, 255);
                txtUserName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);

            }
        }

        private void txtPassword_Validating_1(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))

            {

                e.Cancel = true;
                txtPassword.FocusedState.BorderColor = Color.FromArgb(255, 77, 77);
                txtPassword.BorderColor = Color.FromArgb(255, 77, 77);
                errorProvider1.SetError(txtPassword, "Please enter Your password");

            }

            else

            {

                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
                txtPassword.BorderColor = Color.FromArgb(94, 148, 255);
                txtPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);

            }
        }

        private void txtUserName_TextChanged_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtUserName.Text))

            {
                errorProvider1.SetError(txtPassword, "");
                txtUserName.BorderColor = Color.FromArgb(94, 148, 255);
                txtPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);

            }


        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtPassword.Text))

            {
                errorProvider1.SetError(txtUserName, "");
                txtPassword.BorderColor = Color.FromArgb(94, 148, 255);
                txtPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);

            }

          
        }

        private void txtPassword_IconRightClick(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '\0')
            {

                txtPassword.PasswordChar = '*';
                txtPassword.IconRight = FontAwesome.Sharp.IconChar.EyeSlash.ToBitmap(Color.Black, 22);
            }
            else
            {

                txtPassword.PasswordChar = '\0';
                txtPassword.IconRight = FontAwesome.Sharp.IconChar.Eye.ToBitmap(Color.Black, 22);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // txtPassword.IconRight = FontAwesome.Sharp.IconChar.EyeSlash.ToBitmap(Color.Black, 22);

            string Username = "";
            string Password = "";

            if (ClsGlobal.GetStoredCredential(ref Username, ref Password))
            {
              if (  txtUserName.Text == Username && txtPassword.Text == Password)
                {
                    //MessageBox.Show("Login successful!");
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }
              

            }
          

            //string username = txtUserName.Text;
            //string password = txtPassword.Text;


            //if (CheRememberMe.Checked)
            //{

            //    ClsGlobal.RememberUsernameAndPassword(username, password);
            //}
            //else
            //{

            //    ClsGlobal.RememberUsernameAndPassword("", "");
            //}

            FrmMain MainForm = new FrmMain();
            MainForm.Show();
            this.Hide();


            //ClsUser User = ClsUser.FindByUsernameAndPassword(username, password, ref ErrorMessage);

            //if (User != null)

            //{

            //    if (User.Status == 0)

            //    {

            //        MessageBox.Show("This account is inactive. Please contact the system administrator.",
            //        "Account Inactive",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error);

            //        return;
            //    }

            //    User.UserName = username;

            //    ClsGlobal.CurrentUser = User;

            //    if (CheRememberMe.Checked)
            //    {

            //        ClsGlobal.RememberUsernameAndPassword(username, password);
            //    }
            //    else
            //    {

            //        ClsGlobal.RememberUsernameAndPassword("", "");
            //    }

            //    FrmMain MainForm = new FrmMain();
            //    MainForm.Show();
            //    this.Hide();

            //}
            //else
            //{

            //    MessageBox.Show("This User is not found. Please enter the correct User.",
            //      "Invalid username or password!",
            //      MessageBoxButtons.OK,
            //      MessageBoxIcon.Error);
            //}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            FrmForgotPassword frm = new FrmForgotPassword();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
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

    }
}
