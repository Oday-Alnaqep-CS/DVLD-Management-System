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
    public partial class ctrlUserCard : UserControl
    {

        private clsUser _User;
        private int _UserID;
        public int UserID
        {
            get { return _UserID; }
        }

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;  
            _User = clsUser.FindUserByUserID(_UserID); 

            if (_User == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No User with UserID " + _UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserInfo();
        }

        private void _FillUserInfo()
        {
            ctrlShowPersonCard1.LoadPersonInfo(_User.PersonID);
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();

            if (_User.IsActive)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";

        }

        private void _ResetPersonInfo()
        {
            ctrlShowPersonCard1.ResetPersonInfo();
            lblIsActive.Text = "???";
            lblUserID.Text = "???";
            lblUserName.Text = "???";

        }

        private void ctrlUserCard_Load(object sender, EventArgs e)
        {

        }
    }
}
