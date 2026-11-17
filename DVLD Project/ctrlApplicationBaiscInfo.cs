using Course19;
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
    public partial class ctrlApplicationBaiscInfo : UserControl
    {
        private clsApplication _Application;
        public ctrlApplicationBaiscInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.FindApplication(ApplicationID);

            if (_Application != null)
            {
                lblApplicationBasicID.Text = _Application.ApplicationID.ToString();
                lblStatus.Text = _Application.StatusText;
                lblFees.Text = _Application.PaidFees.ToString();
                lblType.Text = clsApplicationType.Find(_Application.ApplicationTypeID).Title;
                lblApplicant.Text = _Application.ApplicationFullName;
                lblDate.Text = clsFormat.DateToShort(_Application.ApplicationDate);
                lblStatusDate.Text = clsFormat.DateToShort(_Application.LastStatusDate);
                lblCreatedByUser.Text = _Application.CreatedByUser.ToString();  
            }
            else
            {
                 
                ResetApplicationInfo();
                MessageBox.Show("No Application with ID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ResetApplicationInfo()
        {
            lblApplicationBasicID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblFees.Text = "[$$$$]";
            lblType.Text = "[????]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[??/??/????]";
            lblStatusDate.Text = "[??/??/????]";
            lblCreatedByUser.Text = "[????]";
            _Application = null;
        }

        private void lkViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo(_Application.ApplicatPersonID);
            frm.ShowDialog();
        }

    }
}
