using System;
using DVLD_DataAccess;
using System.Data;
using BussinseLayer;
using System.Windows;

namespace DVLD_Buisness
{
    public  class clsLicense
    {
        public enum enMode { AddNew = 0, Update= 1}
        public enMode _Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 }

        public int LicenseID { get; set; }
        public int ApplicaitonID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActice { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get
            {
                switch (IssueReason)
                {
                    case enIssueReason.FirstTime:
                        return "First Time";
                    case enIssueReason.Renew:
                        return "Renew";
                    case enIssueReason.DamagedReplacement:
                        return "Damaged Replacement";
                    case enIssueReason.LostReplacement:
                        return "Lost Replacement";
                    default:
                        return "Unknown";
                }
            }
        }
        public int CreatedByUserID { get; set; }
        public clsDetainedLicense DetainedInfo;
 
        public int ApplicationID
        {
            get { return ApplicaitonID; }
            set { ApplicaitonID = value; }
        }

        public bool IsActive
        {
            get { return IsActice; }
            set { IsActice = value; }
        }

        public clsLicense()
        {
            LicenseID = -1;
            ApplicaitonID = -1;
            DriverID = -1;
            LicenseClassID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = string.Empty;
            PaidFees = 0;
            IsActice = true;
            IssueReason = (enIssueReason)0;
            CreatedByUserID = -1;
            _Mode = enMode.AddNew;
        }

        private clsLicense(int licenseID, int applicationID, int driverID, int licenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, enIssueReason issueReason, int createdByUserID)
        {
           this.LicenseID = licenseID;
           this.ApplicaitonID = applicationID;
           this.DriverID = driverID;
           this.LicenseClassID = licenseClassID;
           this.IssueDate = issueDate;
           this.ExpirationDate = expirationDate;
           this.Notes = notes;
           this.PaidFees = paidFees;
           this.IsActice = isActive;
           this.IssueReason = issueReason;
           this.CreatedByUserID = createdByUserID;

            this.DriverInfo = clsDriver.Find(this.DriverID);
            this.LicenseClassInfo = clsLicenseClass.Find(this.LicenseClassID);
            this.DetainedInfo = clsDetainedLicense.FindByLicenseID(licenseID);
           
           this._Mode = enMode.Update;
        }

        private bool AddNewLicense()
        {
            this.LicenseID =  clsLicenseData.AddNewLicense(this.ApplicaitonID, this.DriverID, this.LicenseClassID,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, Convert.ToByte(this.IsActice),
                (byte)this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(this.LicenseID, this.ApplicaitonID, this.DriverID, this.LicenseClassID,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, Convert.ToByte(this.IsActice),
                (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            if (_Mode == enMode.AddNew)
            {
                if (!AddNewLicense())
                    return false;

                _Mode = enMode.Update;
                return true;
            }

            return UpdateLicense();
        }

        public static clsLicense Find(int licenseID)
        {
            int applicationID = -1, driverID = -1, licenseClassID = -1, createdByUserID = -1;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            string notes = string.Empty;
            byte issueReason = 0;
            decimal paidFees = 0;
            byte isActive = 0;

            if (!clsLicenseData.GetLicenseInfoByID(licenseID, ref applicationID, ref driverID,ref licenseClassID, ref issueDate, ref expirationDate, ref notes, ref paidFees,
                ref isActive, ref issueReason, ref createdByUserID))
                return null;

            return new clsLicense(licenseID, applicationID, driverID, licenseClassID, issueDate,expirationDate, notes, paidFees, Convert.ToBoolean(isActive),
                (enIssueReason)issueReason, createdByUserID);
        }

        public static clsLicense FindByApplicationID(int applicationID)
        {
            int licenseID = -1, driverID = -1, licenseClassID = -1, createdByUserID = -1;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            string notes = string.Empty;
            byte issueReason = 0;
            decimal paidFees = 0;
            byte isActive = 0;

            if (!clsLicenseData.GetLicenseInfoByApplicationID(applicationID, ref licenseID, ref driverID,
                ref licenseClassID, ref issueDate, ref expirationDate, ref notes, ref paidFees,
                ref isActive, ref issueReason, ref createdByUserID))
                return null;

            return new clsLicense(licenseID, applicationID, driverID, licenseClassID, issueDate,
                expirationDate, notes, paidFees, Convert.ToBoolean(isActive),
                (enIssueReason)issueReason, createdByUserID);
        }

        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }

        public static DataTable GetDriverLicenses(int driverID)
        {
            return clsLicenseData.GetDriverLicenses(driverID);
        }

        public static bool IsLicenseExistsByPerosnID(int personID, int licenseClassID)
        {
            return (clsLicenseData.GetActiveLicenseIDByPersonID(personID, licenseClassID) != -1);

        }

        public static int GetActiveLicenseIDByPersonID(int personID, int licenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(personID, licenseClassID);
        }

        public static int GetLicenseIDByApplicationID(int ApplicationID)
        {
            return clsLicenseData.GetLicenseIDByApplicationID(ApplicationID);
        }

        public int GetActiveLicenseIDByPersonID(int personID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(personID,this.LicenseClassID);
        }

        public static bool IsActiveLicense(int LicenID)
        {
            return clsLicenseData.IsActiveLicense(LicenID);
        }

        public bool DeactivateCurrentlicense()
        {
            return (clsLicenseData.DeactivateLicense(this.LicenseID));

        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            ApplicationID = -1;

            if (LicenseID == -1 || DriverInfo == null)
                return false;

            const clsApplication.enApplicationType applicationType =
                clsApplication.enApplicationType.ReplaceDetainedDrivingLicense;
            clsApplicationType applicationTypeInfo = clsApplicationType.Find((int)applicationType);

            if (applicationTypeInfo == null)
                return false;

            clsApplication application = new clsApplication
            {
                ApplicatPersonID = DriverInfo.PersonID,
                ApplicationDate = DateTime.Now,
                ApplicationTypeID = (int)applicationType,
                ApplicationStatus = clsApplication.enApplicationStatus.Completed,
                LastStatusDate = DateTime.Now,
                PaidFees = applicationTypeInfo.Fees,
                CreatedByUser = ReleasedByUserID
            };

            if (!application.Save())
                return false;

            ApplicationID = application.ApplicationID;

            return clsLicenseData.ReleaseDetainedLicense(LicenseID, ReleasedByUserID, ApplicationID);
        }

        public bool IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public clsLicense RenewLicense(string Notes , int CreateByUserID)
        {
            if (LicenseID == -1 || DriverInfo == null || LicenseClassInfo == null ||
                !IsLicenseExpired() || !IsActive)
                return null;

            clsApplicationType ApplicationTypeInfo = clsApplicationType.Find(
                (int)clsApplication.enApplicationType.RenemDrivingLicense);

            if (ApplicationTypeInfo == null)
                return null;

            clsApplication Application = new clsApplication();

            Application.ApplicatPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.LastStatusDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenemDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.PaidFees = ApplicationTypeInfo.Fees;
            Application.CreatedByUser = CreateByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicaitonID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.CreatedByUserID = CreatedByUserID;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;

            if (!NewLicense.Save())
                return null;

            if (!DeactivateCurrentlicense())
                return null;

            return NewLicense;

        }

        public clsLicense Replace(enIssueReason IssueReason, int CreatedByUserID)
        {

            if (DriverInfo == null || LicenseClassInfo == null || LicenseID == -1)
                return null;

            clsApplication.enApplicationType ApplicationType = IssueReason == enIssueReason.DamagedReplacement
                    ? clsApplication.enApplicationType.ReplaceDamageDrivaingLicense
                    : clsApplication.enApplicationType.ReplaceLostDrivingLicense;

            clsApplicationType ApplicationTypeInfo = clsApplicationType.Find((int)ApplicationType);
            if (ApplicationTypeInfo == null)
                return null;

            clsApplication Application = new clsApplication
            {
                ApplicatPersonID = DriverInfo.PersonID,
                ApplicationDate = DateTime.Now,
                ApplicationTypeID = (int)ApplicationType,
                ApplicationStatus = clsApplication.enApplicationStatus.Completed,
                LastStatusDate = DateTime.Now,
                PaidFees = ApplicationTypeInfo.Fees,
                CreatedByUser = CreatedByUserID
            };

            if (!Application.Save())
                return null;

            clsLicense NewLicense = new clsLicense
            {
                ApplicaitonID = Application.ApplicationID,
                DriverID = this.DriverID,
                LicenseClassID = this.LicenseClassID,
                IssueDate = DateTime.Now,
                ExpirationDate = this.ExpirationDate,
                Notes = this.Notes,
                PaidFees = 0,//because it's repalcement
                IsActice = true,
                IssueReason = IssueReason,
                CreatedByUserID = CreatedByUserID
            };

            if (!NewLicense.Save())
                return null;

            if (!DeactivateCurrentlicense())
                return null;

            return NewLicense;
        }

        public int Detain(decimal Fees, int UserID)
        {

            clsDetainedLicense _Detaind = new clsDetainedLicense();

            _Detaind.DetainDate = DateTime.Now;
            _Detaind.CreatedByUserID = UserID;
            _Detaind.FineFees = Fees;
            _Detaind.LicenseID = this.LicenseID;

            if (!_Detaind.Save())
            {
                return -1;
            }

            return _Detaind.DetainID;
        }

        public bool Release(int UserID, ref int ApplicationID)
        {
            clsApplication _Application = new clsApplication();
            _Application.ApplicationDate = DateTime.Now;
            _Application.ApplicationDate = DateTime.Now;
            _Application.ApplicationTypeID = Convert.ToInt32(clsApplication.enApplicationType.ReplaceDetainedDrivingLicense);
            _Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _Application.CreatedByUser = UserID;
            _Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceDetainedDrivingLicense).Fees;
            _Application.ApplicatPersonID = this.DriverInfo.PersonID;
            if (!_Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = _Application.ApplicationID;

            return this.DetainedInfo.Release(UserID, _Application.ApplicationID);
        }
    }
}
