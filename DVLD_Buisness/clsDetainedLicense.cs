using System;
using DVLD_DataAccess;
using System.Data;

namespace DVLD_Buisness
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleasedDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public clsUser ReleasedByUserInfo { get; set; }
        public int ReleasedApplicationID { get; set; }

        public clsDetainedLicense()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleasedDate = DateTime.MinValue;
            ReleasedByUserID = -1;
            ReleasedApplicationID = -1;
            Mode = enMode.AddNew;
        }

        private clsDetainedLicense(int detainID, int licenseID, DateTime detainDate,
            decimal fineFees, int createdByUserID, bool isReleased, DateTime releaseDate,int releasedByUserID, int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            CreatedByUserInfo = clsUser.FindUserByUserID(createdByUserID);
            IsReleased = isReleased;
            ReleasedDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleasedByUserInfo = releasedByUserID == -1 ? null : clsUser.FindUserByUserID(releasedByUserID);
            ReleasedApplicationID = releaseApplicationID;
            Mode = enMode.Update;
        }

        private bool AddNewDetainedLicense()
        {
            DetainID = clsDetainedLicenseData.AddNewDetainedLicense(LicenseID, DetainDate, FineFees, CreatedByUserID);
            return DetainID != -1;
        }

        private bool UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID);
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (!AddNewDetainedLicense())
                    return false;

                Mode = enMode.Update;
                CreatedByUserInfo = clsUser.FindUserByUserID(CreatedByUserID);
                return true;
            }

            return UpdateDetainedLicense();
        }

        public static clsDetainedLicense Find(int detainID)
        {
            int licenseID = -1, createdByUserID = -1, releasedByUserID = -1, releaseApplicationID = -1;
            DateTime detainDate = DateTime.MinValue, releaseDate = DateTime.MinValue;
            decimal fineFees = 0;
            bool isReleased = false;

            if (!clsDetainedLicenseData.GetDetainedLicenseInfoByID(detainID,ref licenseID, ref detainDate, ref fineFees, ref createdByUserID,
                                                                   ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
                return null;

            return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees,
                createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
        }

        public static clsDetainedLicense FindByLicenseID(int licenseID)
        {
            int detainID = -1, createdByUserID = -1, releasedByUserID = -1, releaseApplicationID = -1;
            DateTime detainDate = DateTime.MinValue, releaseDate = DateTime.MinValue;
            decimal fineFees = 0;
            bool isReleased = false;

            if (!clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(licenseID,ref detainID, ref detainDate, ref fineFees, ref createdByUserID,
                                                                           ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
                return null;

            return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees,createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }

        public bool Release(int releasedByUserID, int releaseApplicationID)
        {
            if (DetainID == -1 || IsReleased)
                return false;

            if (!clsDetainedLicenseData.ReleaseDetainedLicense(DetainID, releasedByUserID, releaseApplicationID))
                return false;

            IsReleased = true;
            ReleasedDate = DateTime.Now;
            ReleasedByUserID = releasedByUserID;
            ReleasedByUserInfo = clsUser.FindUserByUserID(releasedByUserID);
            ReleasedApplicationID = releaseApplicationID;
            return true;
        }

        public bool ReleaseDetainedLicense(int releasedByUserID, int releaseApplicationID)
        {
            return Release(releasedByUserID, releaseApplicationID);
        }

        public static bool IsLicenseDetained(int licenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(licenseID);
        }
    }
}
