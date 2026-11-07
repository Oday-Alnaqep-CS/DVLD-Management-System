using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
#pragma warning disable 

namespace DVLD_Project
{
    public partial class FrmForgotPassword : Form
    {

        private string selectedMethod = "";
        public FrmForgotPassword()
        {
            InitializeComponent();
        }

        private void FrmForgotPassword_Load(object sender, EventArgs e)
        {

        }

        private void SelectOption(Guna2Button selectedPanel, string methodType)
        {

            btnSendEmail.BorderColor = Color.FromArgb(220, 225, 230);
            btnSendEmail.BorderThickness = 1;

            btnSendWhatsApp.BorderColor = Color.FromArgb(220, 225, 230);
            btnSendWhatsApp.BorderThickness = 1;

            btnSendSMS.BorderColor = Color.FromArgb(220, 225, 230);
            btnSendSMS.BorderThickness = 1;

         
            selectedPanel.BorderColor = Color.FromArgb(0, 122, 204);  
            selectedPanel.BorderThickness = 2;                        

           
            selectedMethod = methodType;

 
        }

        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            SelectOption(btnSendEmail, "Email");
        }

        private void btnSendWhatsApp_Click(object sender, EventArgs e)
        {
            SelectOption(btnSendWhatsApp, "Whatsap");
        }

        private void btnSendSMS_Click(object sender, EventArgs e)
        {
            SelectOption(btnSendSMS, "SMS");
        }

        private async void btnContinue_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMethod))
            {
                MessageBox.Show("Please select a sending method first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedMethod == "Email")
            {
                
                bool isSent = await clsEmailSender.SendPasswordToEmailAsync("alnaqepoday105@gmail.com", "HHHHH");
              //  bool isSent = await clsEmailSender.SendPasswordToEmailAsync("mohammedabdullahnomanqaid@gmail.com", "KOKO");
              //  bool isSent = await clsEmailSender.SendPasswordToEmailAsync("alnaqepoday105@gmail.com", "DVLD123");


                if (isSent)
                {
                    MessageBox.Show("Password sent successfully to Email!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (selectedMethod == "Whatsap")
            {
                 
                string phoneNumber = "967770000000"; 
                string password = "DVLD123";          

                try
                {
                    
                    phoneNumber = phoneNumber.Trim().Replace("+", "").Replace(" ", "");
                    string message = Uri.EscapeDataString($"Hello,\n\nYour account password is: {password}");
                    string url = $"https://wa.me/{phoneNumber}?text={message}";

                   
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url)
                    {
                        UseShellExecute = true
                    });

                    MessageBox.Show("WhatsApp opened successfully. Please click send!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to open WhatsApp: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (selectedMethod == "SMS")
            {
                
                MessageBox.Show("SMS service is not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBacktoLogin_Click(object sender, EventArgs e)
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
