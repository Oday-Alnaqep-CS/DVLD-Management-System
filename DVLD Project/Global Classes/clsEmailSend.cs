using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class clsEmailSender
{
    public static async Task<bool> SendEmailAsync(string userEmail, string message)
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
                    mail.From = new MailAddress(fromEmail, "DVLD System");
                    mail.To.Add(userEmail);

                    mail.Subject = "Message From DVLD System";
                    mail.SubjectEncoding = Encoding.UTF8;

                    mail.IsBodyHtml = true;
                    mail.BodyEncoding = Encoding.UTF8;

                    string safeMessage = WebUtility.HtmlEncode(message)
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>");

                    mail.Body = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
</head>

<body style='margin:0; padding:30px 10px;
             background-color:#f4f6f9;
             font-family:Arial,sans-serif;'>

    <div style='max-width:600px; margin:auto;
                background-color:#ffffff;
                border:1px solid #e5e7eb;
                border-radius:12px;
                overflow:hidden;'>

        <!-- Header -->
        <div style='background-color:#172554;
                    padding:30px 20px;
                    text-align:center;'>

            <h1 style='color:#ffffff;
                       font-size:27px;
                       margin:0;'>
                DVLD System
            </h1>

            <p style='color:#bfdbfe;
                      font-size:14px;
                      margin:10px 0 0;'>
                Digital Vehicle License Department
            </p>

        </div>

        <!-- Message Content -->
        <div style='padding:30px;'>

            <h2 style='color:#1e293b;
                       font-size:21px;
                       margin-top:0;'>
                Hello,
            </h2>

            <p style='color:#475569;
                      font-size:15px;
                      line-height:1.8;'>
                We have a message for you.
                Please find the details below:
            </p>

            <div style='background-color:#f8fafc;
                        border-left:4px solid #2563eb;
                        padding:20px;
                        margin:25px 0;
                        border-radius:5px;
                        color:#334155;
                        font-size:15px;
                        line-height:1.8;
                        word-wrap:break-word;'>

                " + safeMessage + @"

            </div>

            <p style='color:#64748b;
                      font-size:13px;
                      line-height:1.7;'>
                This email was sent automatically
                by DVLD System.
            </p>

        </div>

        <!-- Footer -->
        <div style='background-color:#f8fafc;
                    padding:18px;
                    text-align:center;
                    border-top:1px solid #e5e7eb;'>

            <p style='color:#94a3b8;
                      font-size:12px;
                      margin:0;'>
                © DVLD System - All Rights Reserved
            </p>

        </div>

    </div>

</body>
</html>";

                    await smtp.SendMailAsync(mail);

                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Failed to send email: " + ex.Message,
                "Email Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            return false;
        }
    }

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