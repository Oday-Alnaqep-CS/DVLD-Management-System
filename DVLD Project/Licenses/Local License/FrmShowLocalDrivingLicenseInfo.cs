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
    public partial class FrmShowLocalDrivingLicenseInfo : Form
    {
        private int _LicenseID;
        public FrmShowLocalDrivingLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmShowDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlDriverlicenseInfo1.LoadLicenseInfo(_LicenseID);
        }
    }
}
