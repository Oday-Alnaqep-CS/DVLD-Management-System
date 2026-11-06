using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

#pragma warning disable
namespace DVLD_Project
{
    public class clsUtil
    {
        private static string _GenerateGUID()
        {
            Guid NewGUID = Guid.NewGuid();
            return NewGUID.ToString();
        }

        public static bool _CreateFolderIfNotExists(string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating folder: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static string _ReplaceFileNameWithGUID(string SourceFile)
        {
            FileInfo Info = new FileInfo(SourceFile);
            string ext = Info.Extension;

            return _GenerateGUID() + ext;
        }

        public static bool CopyImageToProjectImagesFolder(ref string SourceFile)
        {
            //string DestinationFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DVLD_People_Images");
            string DestinationFolder = @"C:\DVLD_People_Images\";
            if (!_CreateFolderIfNotExists(DestinationFolder))
            {
                return false;
            }

             string destinationFile = DestinationFolder + _ReplaceFileNameWithGUID(SourceFile);

            try
            {
                File.Copy(SourceFile, destinationFile, true);
               // MessageBox.Show("Copied successfully to: " + destinationFile);
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

             SourceFile = destinationFile;
            return true;
        }
    }
}