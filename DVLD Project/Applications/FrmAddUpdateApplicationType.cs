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
    public partial class FrmAddUpdateApplicationType : Form
    {
        private int _ID;
        private clsApplicationType _ApplicationType;
        public FrmAddUpdateApplicationType()
        {
            InitializeComponent();
         
        }

        public FrmAddUpdateApplicationType(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void FrmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            if (_ID > 0)
            {


                _ApplicationType = clsApplicationType.Find(_ID);

                lblID.Text = _ID.ToString();
                txtTitle.Text = _ApplicationType.Title;
                txtFees.Text = _ApplicationType.Fees.ToString();
            }

            else
            {
                lblID.Text = "???";
                txtTitle.Text = "";
                txtFees.Text = "";
            }

        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Please Enter Title");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTitle, null);
            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Please Enter Fees");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFees, null);
            }
          
        }

        private void txtFees_TextChanged(object sender, EventArgs e)
        {

            if (!clsValidatoin.IsNumber(txtFees.Text))
            {
              
                errorProvider1.SetError(txtFees, "InValid Number");
            }
            else
            {
              
                errorProvider1.SetError(txtFees, null);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fildes are not valid! please check the form and try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _ApplicationType.Title = txtTitle.Text.Trim();
            _ApplicationType.Fees = Convert.ToInt32(txtFees.Text.Trim());

            if (_ApplicationType.Save())
            {
                lblID.Text = _ApplicationType.ID.ToString();
                MessageBox.Show("Application Type Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved Successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnCancel_Click(object sender, EventArgs e)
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
