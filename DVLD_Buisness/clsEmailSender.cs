using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class clsEmailSender
{
    public static async Task<bool> SendPasswordToEmailAsync(string userEmail, string password)
    {
        try
        {
            string fromEmail = "alnaqepoday13@gmail.com";
            string appPassword = "fxnytydgdgrugwzt"; 

            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                smtp.EnableSsl = true;

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail, "Password Recovery System");
                    mail.To.Add(userEmail);
                    mail.Subject = "Your Account Password";

                    
                    mail.IsBodyHtml = true;
                    mail.Body = @"
                        <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; background-color: #f9f9f9;'>
                            <h2 style='color: #2c3e50;'>Password Recovery</h2>
                            <p style='font-size: 16px; color: #555;'>Hello,</p>
                            <p style='font-size: 16px; color: #555;'>Your account password in DVLD System is:</p>
                            <div style='background-color: #ffffff; padding: 12px 20px; border-left: 4px solid #3498db; font-size: 20px; font-weight: bold; color: #2c3e50; display: inline-block; margin-top: 10px;'>
                                " + password + @"
                            </div>
                            <p style='font-size: 13px; color: #999; margin-top: 25px;'>If you did not request this, please ignore this email.</p>
                        </div>";
 
                    await smtp.SendMailAsync(mail);
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to send email: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}