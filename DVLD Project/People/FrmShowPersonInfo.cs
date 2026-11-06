using Course19;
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
    public partial class FrmShowPersonInfo : Form
    {
        public FrmShowPersonInfo(int PersonID)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        public FrmShowPersonInfo(string NationalNo)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(NationalNo);
        }

        private void btnCancel_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterLeave(btnCancel, 88, 31);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterLeave(btnCancel, 86, 29);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
