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
    public partial class FrmTakeTest : Form
    {
        private int _AppointmentID = -1;
        private clsTestType.enTestType _TestTypeID;

        private int _TestID;
        private clsTest _Test;

        public FrmTakeTest(int AppointmentID , clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestTypeID = TestTypeID;
        }

        private void FrmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.TestTypeID = _TestTypeID;
            ctrlScheduledTest1.LoadInfo(_AppointmentID);

            _TestID = ctrlScheduledTest1.TestID;
            if (_TestID != -1)
            {
                _Test = clsTest.FindTest(_TestID);
                if (_Test.TestResult)
                    rbPass.Checked = true;

                else
                    rbFaild.Checked = true;
                tbNote.Text = _Test.Notes;

                lbWhenLocked.Enabled = false;
                rbFaild.Enabled = false;
                rbPass.Enabled = false;
                btnSave.Enabled = true;

            }
            else
                _Test = new clsTest();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save ? After that you can not change the Pass/Fail Result after you save.", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.Cancel)
                return;


            _Test.TestAppointmentID = _AppointmentID;
            _Test.CreatedByUserID = ClsGlobal.CurrentUser.UserID;
            _Test.Notes = tbNote.Text.Trim();
            _Test.TestResult = rbPass.Checked ;

            if (_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Data did not Saved.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
