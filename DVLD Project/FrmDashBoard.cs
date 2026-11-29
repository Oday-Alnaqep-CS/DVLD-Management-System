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
    public partial class FrmDashBoard : Form
    {
        public FrmDashBoard()
        {
            InitializeComponent();
        }

        private void PeopleInfoMenuItem_Click(object sender, EventArgs e)
        {
            FrmListPeople frm = new FrmListPeople();
            frm.ShowDialog();
        }

        private void UsersInfoMenuItem_Click(object sender, EventArgs e)
        {
            FrmListUsers frm = new FrmListUsers();
            frm.ShowDialog();
        }

        private void SignOutMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmLogin frm = new FrmLogin();
            frm.ShowDialog();
        }

        private void CurrentUserInfoMenuItem_Click(object sender, EventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo(ClsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void ChangeUserPasswordMenuItem_Click(object sender, EventArgs e)
        {
            FrmChangePassword frm = new FrmChangePassword(ClsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void ManageApplicationTypesMenuItem_Click(object sender, EventArgs e)
        {
            FrmListApplicationTypes frm = new FrmListApplicationTypes();
            frm.ShowDialog();
        }

        private void ManageTestTypeMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageTestType frm = new FrmManageTestType();
            frm.ShowDialog();
        }

        private void AddLocalDrivingLicenseApplicationMenuItem_Click(object sender, EventArgs e)
        {
            FrmLAddUpdateLocalDrivingLicenseApplication frm = new FrmLAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void AddInternationalDrivingLicenseApplicationMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAddInternationalLicenseApplicaiton();
            frm.ShowDialog();
        }

        private void ShowLocalDrivingLicenseApplicationStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmShowLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void ShowInternationalDrivingLicenseApplicationStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmManageInternationalLicense();
            frm.ShowDialog();
        }
        private void RenewLocalDrivingLicenseMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void ReplacementforDamageandLostLicenseMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmReplaceLostOrDamageLicenseApplication();
            frm.ShowDialog();
        }

        private void DriversMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmListDrivers();
            frm.ShowDialog();
        }

        private void AddDetainLicenseMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmDetainedLicenseApplication();
            frm.ShowDialog();
        }


        private void ReleaseDetainLicenseMenuItem_Click(object sender, EventArgs e)
        { 
            Form frm = new FrmRelaceDetainedLIcense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            Form frm = new FrmShowLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {

            Form frm = new FrmRelaceDetainedLIcense();
            frm.ShowDialog();
        }
    }
}
