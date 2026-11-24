using System;
using System.Data;
using DVLD_DataAccess;
using BussinseLayer;

namespace DVLD_Buisness
{
    public class clsInternationalLicense :clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 }

        public enMode Mode { get;  set; }
        public int InternationalLicenseID { get;  set; }
        public int DriverID { get;  set; }
        public int IssuedUsingLocalLicenseID { get;  set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get;  set; }
        public clsDriver DriverInfo { get; set; }

        public clsInternationalLicense()
        {
            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;
            this.CreatedByUserID = -1;
            this.ApplicationTypeID = (int)enApplicationType.NewInternationalLicense;
            this.Mode = enMode.AddNew;
        }

        public clsInternationalLicense(int applicationID, int applicantPersonID,
            DateTime applicationDate, enApplicationStatus applicationStatus,
            DateTime lastStatusDate, decimal paidFees, int createdByUserID,
            int internationalLicenseID, int driverID, int issuedUsingLocalLicenseID,
            DateTime issueDate, DateTime expirationDate, bool isActive)
        {
            base.ApplicationID = applicationID;
            base.ApplicatPersonID = applicantPersonID;
            base.ApplicationDate = applicationDate;
            base.ApplicationTypeID = (int)enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = applicationStatus;
            base.LastStatusDate = lastStatusDate;
            base.PaidFees = paidFees;
            base.CreatedByUser = createdByUserID;
             
            this.InternationalLicenseID = internationalLicenseID;
            this.DriverID = driverID;
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;
            this.CreatedByUserID = createdByUserID;
            this.DriverInfo = clsDriver.Find(DriverID);
            this.Mode = enMode.Update;
        }

        private clsInternationalLicense(int internationalLicenseID, int applicationID, int driverID,
            int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int createdByUserID)
        {
            this.InternationalLicenseID = internationalLicenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;
            this.CreatedByUserID = createdByUserID;
            this.DriverInfo = clsDriver.Find(DriverID);
            this.Mode = enMode.Update;
        }

        private bool AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicensesData.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate,
                this.ExpirationDate, this.IsActive, this.CreatedByUserID);

            return InternationalLicenseID != -1;
        }

        private bool UpdateInternationalLicense()
        {
            return clsInternationalLicensesData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }

        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if (!base.Save())
                return false;

            if (Mode == enMode.AddNew)
            {
                if (!AddNewInternationalLicense())
                    return false;

                Mode = enMode.Update;
                DriverInfo = clsDriver.Find(DriverID);
                return true;
            }

            return UpdateInternationalLicense();
        }

        public static clsInternationalLicense Find(int internationalLicenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int issuedUsingLocalLicenseID = -1;
            int createdByUserID = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            bool isActive = false;

            if (!clsInternationalLicensesData.GetInternationallicenseInfoByID(internationalLicenseID, ref applicationID, ref driverID,
                ref issuedUsingLocalLicenseID, ref issueDate, ref expirationDate,ref isActive, ref createdByUserID))
            {
                return null;
            }

            clsApplication application = clsApplication.FindApplication(applicationID);
            if (application == null)
                return null;

            return new clsInternationalLicense(applicationID, application.ApplicatPersonID,
                application.ApplicationDate, application.ApplicationStatus, application.LastStatusDate,
                application.PaidFees, createdByUserID, internationalLicenseID, driverID,
                issuedUsingLocalLicenseID, issueDate, expirationDate, isActive);
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicensesData.GetAllInternationalLicenses();
        }

        public static DataTable GetDriverInternationalLicenses(int driverID)
        {
            return clsInternationalLicensesData.GetDriverInternationalLicenses(driverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int driverID)
        {
            return clsInternationalLicensesData.GetActiveInternationalLicenseIDByDriverID(driverID);
        }

        public static bool IsInternationalLicenseExistsByDriverID(int driverID)
        {
            return GetActiveInternationalLicenseIDByDriverID(driverID) != -1;
        }
    }
}
