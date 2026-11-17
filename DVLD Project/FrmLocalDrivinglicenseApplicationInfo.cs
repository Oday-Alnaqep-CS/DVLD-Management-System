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
    public partial class FrmLocalDrivinglicenseApplicationInfo : Form
    {
        private int _LocalDrivingLicenaeApplicationID = -1;
        public FrmLocalDrivinglicenseApplicationInfo(int LocalDrivingLicenaeApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenaeApplicationID = LocalDrivingLicenaeApplicationID;
        }

        private void FrmLocalDrivinglicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLoacalDrivingAppID(_LocalDrivingLicenaeApplicationID);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
