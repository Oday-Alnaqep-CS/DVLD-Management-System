using DVLD_DataAccess;
using System.Collections;

namespace DVLD_Buisness
{
    public class clsTest
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode _Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo;
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public clsTest()
        {
            TestID = -1;
            TestAppointmentID = -1;
            Notes = string.Empty;
            CreatedByUserID = -1;
            _Mode = enMode.AddNew;
        }

        private clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            TestAppointmentInfo = clsTestAppointment.Find(testAppointmentID);
            Notes = notes;
            CreatedByUserID = createdByUserID;
            _Mode = enMode.Update;
        }

        private bool AddNewTest()
        {
            TestID = clsTestData.AddNewTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);
            return TestID != -1;
        }

        private bool UpdateTest()
        {
            return clsTestData.UpdateTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }

        public bool Save()
        {

            if (_Mode == enMode.AddNew)
            {
                if (!AddNewTest())
                    return false;

                _Mode = enMode.Update;
                return true;
            }

            return UpdateTest();
        }

        public static clsTest FindTest(int testID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = string.Empty;
            int createdByUserID = -1;

            bool isFound = clsTestData.GetTestInfoByID(testID, ref testAppointmentID,ref testResult, ref notes, ref createdByUserID);

            return isFound ? new clsTest(testID, testAppointmentID, testResult, notes, createdByUserID) : null;
        }

        public static clsTest GetLastTestperPersonAndLicenseClass(int personID, clsLocalDrivingLicenseApplication localDrivingLicenseApplication, int licenseClassID, clsTestType.enTestType testTypeID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = string.Empty;
            int createdByUserID = -1;

            bool isFound = clsTestData.GetLastTestByPersonAndLicenClassAndTestType(personID, licenseClassID, (int)testTypeID, ref testAppointmentID,
                           ref testResult, ref notes, ref createdByUserID);

            return isFound ? new clsTest(-1, testAppointmentID, testResult, notes, createdByUserID) : null;
        }

        public static byte GetPassedTestCount(int localDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(localDrivingLicenseApplicationID);
        }
    }
}
