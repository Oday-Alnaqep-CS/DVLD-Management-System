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
    public partial class FrmSendToEmail : Form
    {
        clsPerson _Person = new clsPerson();
        private int _PersonID = -1;
        public FrmSendToEmail(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;

        }

        private void _LoadPersonData()
        {
            _Person = clsPerson.Find(_PersonID);
            txtFirstName.Text = _Person.FullName;
            txtNationalNo.Text = _Person.NationalID;
            txtEmail.Text = _Person.Email;
            dtpDateOfBirth.Value = DateTime.Now;


        }

        private void FrmSendToEmail_Load(object sender, EventArgs e)
        {
            _LoadPersonData();
           // MessageBox.Show(_Person.Email);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {

           
            //  await clsEmailSender.SendEmailAsync("alnaqepoday105@gmail.com", "HHHHH");
            if (await clsEmailSender.SendEmailAsync(_Person.Email, txtMessage.Text))
            {
                MessageBox.Show("Message sent successfully to Email!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
