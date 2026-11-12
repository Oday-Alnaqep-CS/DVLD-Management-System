using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Security.Cryptography;
using DVLD_Buisness;

namespace DVLD_Project
{
    public class ClsGlobal
    {

        public static clsUser CurrentUser ;
        public static string Encrypt(string text) =>
      string.IsNullOrEmpty(text) ? "" : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(text), null, DataProtectionScope.CurrentUser));

        public static string Decrypt(string text) =>
            string.IsNullOrEmpty(text) ? "" : Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(text), null, DataProtectionScope.CurrentUser));

        public static bool RememberUsernameAndPassword(string username, string password)


        {

            try
            {



                string filePath = Path.Combine(Application.StartupPath, "RememberMe.txt");


                if (string.IsNullOrEmpty(username) && File.Exists(filePath))


                {

                    File.Delete(filePath);
                    return true;

                }



                string rawData = username + "#//#" + password;


                string encryptedData = Encrypt(rawData);


                File.WriteAllText(filePath, encryptedData);
                return true;


            }

            catch (Exception ex)


            {

                MessageBox.Show("Error: " + ex.Message, "Wronge", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }


        }
        public static bool GetStoredCredential(ref string username, ref string password)


        {

            try
            {

                string filePath = Path.Combine(Application.StartupPath, "RememberMe.txt");

                if (File.Exists(filePath))


                {


                    string encryptedData = File.ReadAllText(filePath);


                    string decryptedData = Decrypt(encryptedData);

                    if (!string.IsNullOrEmpty(decryptedData))


                    {

                        string[] result = decryptedData.Split(new string[] { "#//#" }, StringSplitOptions.None);

                        if (result.Length == 2)


                        {
                            username = result[0];
                            password = result[1];
                            return true;
                        }

                    }

                }


                return false;
            }

            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء استرجاع بيانات الدخول: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


    }
}
