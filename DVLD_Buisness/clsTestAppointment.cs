using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Buisness
{
    public class clsTestAppointment
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID { get; set; }
        public int LocalDrivinglicensApplicationID { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
      //  public int TestTypeID { get; set; }
        public bool IsLocked { get; set; }
        public clsApplication RetakeTestAppInfo { get; set; }
        public clsTestType.enTestType TestTypeID { get; set; }

        public int TestID
        {
            get
            {
                return clsTestAppointmentData.GetTestID(TestAppointmentID);
            }
        }
        public clsTestAppointment()
        {
            TestAppointmentID = -1;
            LocalDrivinglicensApplicationID = -1;
            RetakeTestApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = false;
            TestTypeID = clsTestType.enTestType.Vision;
            Mode = enMode.AddNew;
        }

        private clsTestAppointment(int TestAppointmentID, int LocalDrivinglicensApplicationID,
            int RetakeTestApplicationID, DateTime AppointmentDate, decimal PaidFees,
            int CreatedByUserID, int TestTypeID, bool IsLocked)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.LocalDrivinglicensApplicationID = LocalDrivinglicensApplicationID;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            this.RetakeTestAppInfo = RetakeTestApplicationID == -1 ? null: clsApplication.FindApplication(RetakeTestApplicationID);
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.TestTypeID = (clsTestType.enTestType)TestTypeID;
            this.IsLocked = IsLocked;
            Mode = enMode.Update;
        }

        private bool _AddNewTestAppointment()
        {
            TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment(
                LocalDrivinglicensApplicationID, RetakeTestApplicationID, AppointmentDate,
                Convert.ToDecimal(PaidFees), CreatedByUserID, (int)TestTypeID, IsLocked);

            return TestAppointmentID != -1;
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(TestAppointmentID, (int)TestTypeID, AppointmentDate, (decimal)PaidFees,
                CreatedByUserID, IsLocked, RetakeTestApplicationID);
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (!_AddNewTestAppointment())
                    return false;

                Mode = enMode.Update;
                return true;
            }

            return _UpdateTestAppointment();
        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int LocalDrivingLicenseApplicationID = -1,  CreatedByUserID = -1, TestTypeID = -1,
            RetakeTestApplicationID = -1; DateTime AppointmentDate = DateTime.Now; decimal PaidFees = 0;
            bool IsLocked = false;

            bool IsFound = clsTestAppointmentData.GetTestAppointmentByTestAppointmentID(TestAppointmentID, ref LocalDrivingLicenseApplicationID,
                ref RetakeTestApplicationID, ref AppointmentDate, ref PaidFees,ref CreatedByUserID, ref TestTypeID, ref IsLocked);

            if (!IsFound)
                return null;

            return new clsTestAppointment(TestAppointmentID, LocalDrivingLicenseApplicationID,
                RetakeTestApplicationID, AppointmentDate, Convert.ToDecimal(PaidFees),
                CreatedByUserID, TestTypeID, IsLocked);
        }

        public static clsTestAppointment GetLastTestAppointment(int TestAppointmentID)
        {
            int LocalDrivingLicenseApplicationID = -1,  CreatedByUserID = -1, TestTypeID = -1,
            RetakeTestApplicationID = -1; DateTime AppointmentDate = DateTime.Now; decimal PaidFees = 0;
            bool IsLocked = false;

            bool IsFound = clsTestAppointmentData.GetLastTestAppointment( LocalDrivingLicenseApplicationID, TestTypeID,ref TestAppointmentID,
                ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID);

            if (!IsFound)
                return null;

            return new clsTestAppointment(TestAppointmentID, LocalDrivingLicenseApplicationID,
                RetakeTestApplicationID, AppointmentDate, Convert.ToDecimal(PaidFees),
                CreatedByUserID, TestTypeID, IsLocked);
        }

        public bool Lock()
        {
            bool Result = clsTestAppointmentData.LockTestAppointment(TestAppointmentID, true);
            if (Result)
                IsLocked = true;

            return Result;
        }

        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestType.enTestType TestType)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(this.LocalDrivinglicensApplicationID, (int)TestType);
        }

        public static bool IsThereAnActiveAppointment(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentData.IsThereAnActiveAppointment(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public static int GetTrialNumber(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentData.GetTrialNumber(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public static int GetMaxTestTypeID(int LocalDrivingLicenseApplicationID)
        {
            return clsTestAppointmentData.GetMaxTestTypeID(LocalDrivingLicenseApplicationID);
        }
    }
}
