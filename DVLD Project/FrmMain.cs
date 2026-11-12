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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            FrmListPeople frm = new FrmListPeople();
            frm.ShowDialog();
        }

        private void toolStripMenuItem27_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmLogin frm = new FrmLogin();
            frm.ShowDialog();
        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            FrmListUsers frm = new FrmListUsers();
            frm.ShowDialog();
        }

        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo(ClsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void toolStripMenuItem26_Click(object sender, EventArgs e)
        {
            FrmChangePassword frm = new FrmChangePassword(ClsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }
    }
}
