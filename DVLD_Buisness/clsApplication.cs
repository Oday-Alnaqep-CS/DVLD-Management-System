using DVLD_DataAccess;
using System;
using System.Data;
using static DVLD_Buisness.clsApplication;

namespace DVLD_Buisness
{
    public class clsApplication
    {
        public enum enMode { AddNew = 0 , Update = 1};
        public enum enApplicationType { NewDrivingLicense = 1, RenemDrivingLicense = 2 , ReplaceLostDrivingLicense =3,
               ReplaceDamageDrivaingLicense=4, ReplaceDetainedDrivingLicense =5,  NewInternationalLicense = 6, RetakeTest = 7 };


        public enMode Mode = enMode.AddNew;
        public enum enApplicationStatus { New =1, Cancelled=2, Completed=3};

        public int ApplicationID { get; set; }
        public int ApplicatPersonID { get; set; }
        public clsPerson PersonInfo { get; set; }
        public string ApplicationFullName
        {
            get
            {
                clsPerson PersonInfo = clsPerson.Find(ApplicatPersonID);
                return PersonInfo == null ? "" : PersonInfo.FullName;
            }
        } 
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public clsApplicationType ApplicationTypeInfo;
        public enApplicationStatus ApplicationStatus { get; set; }
        public string StatusText
        {
            get
            {
                switch(ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";

                    case enApplicationStatus.Cancelled:
                        return "Cancelled";

                    case enApplicationStatus.Completed:
                        return "Completed";

                    default:
                        return "Unknown";
                }
                    
            }
        }
        public DateTime LastStatusDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo;

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicatPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.Mode = enMode.AddNew;
        }

        private clsApplication(int ApplicationID, int ApplicatPersonID,
            DateTime ApplicationDate, int ApplicationTypeID,
            enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
            float PaidFees, int CreatedByUserID)
        {

            this.ApplicationID = ApplicationID;
            this.ApplicatPersonID = ApplicatPersonID;
            this.PersonInfo = clsPerson.Find(ApplicatPersonID);
            this.ApplicationID = ApplicationID;
            this.ApplicatPersonID = ApplicatPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeInfo = clsApplicationType.Find(ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUser.FindUserByUserID(CreatedByUserID);
            Mode = enMode.Update;
        }

        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(ApplicatPersonID, ApplicationDate, ApplicationTypeID,
                (byte)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);

            return ApplicationID != -1;
        }

        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(ApplicationID, ApplicatPersonID, ApplicationDate, ApplicationTypeID,
                (byte)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
        }

        public static clsApplication FindApplication(int ApplicationID)
        {
            int ApplicationPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            byte ApplicationStatus = 0;
            DateTime LastStatusDate = DateTime.Now;
            float PaidFees = 0;
            int CreatedByUserID = -1;

            bool IsFound = clsApplicationData.GetApplicationInfoByID(ApplicationID, ref ApplicationPersonID, ref ApplicationDate,
                ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate,ref PaidFees, ref CreatedByUserID);

            if (!IsFound)
                return null;

            return new clsApplication(ApplicationID, ApplicationPersonID, ApplicationDate, ApplicationTypeID,
                (enApplicationStatus)ApplicationStatus, LastStatusDate, PaidFees,CreatedByUserID);
        }

        public static DataTable GetAllApplications()
        {
            return clsApplicationData.GetAllApplications();
        }

        public bool DeleteApplication()
        {
            return clsApplicationData.DeleteApplication(this.ApplicationID);
        } 

        public bool SetCancel()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 2);
        }
        
        public bool SetCompleted()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 3);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (!_AddNewApplication())
                        return false;

                    Mode = enMode.Update;
                    return true;

                case enMode.Update:
                    return _UpdateApplication();

                default:
                    return false;
            }
        }

        public static bool IsApplicationExist(int ApplicationID)
        {
            return clsApplicationData.IsApplicationExist(ApplicationID);
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(this.ApplicatPersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.enApplicationType ApplicationType, int LicenseID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationType, LicenseID);
        }

        public int GetActiveApplicationIDForLicenseClass(clsApplication.enApplicationType ApplicationType,int LicenseID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(this.ApplicatPersonID, (int)ApplicationType, LicenseID);
        }

    }
       
    
}
