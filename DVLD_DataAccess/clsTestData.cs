using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD_DataAccess
{
    public class clsTestData
    {

        public static bool GetTestInfoByID(int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString);
            string Query = "Select * from Tests Where TestID = @TestID";
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@TestID", TestID);

                try
                {
                    Connection.Open();
                    SqlDataReader Reader = Command.ExecuteReader();
                    if (Reader.Read())
                    {
                        IsFound = true;

                        TestAppointmentID = (int)Reader["TestAppointmentID"];
                        TestResult = (bool)Reader["TestResult"];
                        Notes = Reader["Notes"] == DBNull.Value ? string.Empty : (string)Reader["Notes"];
                        CreatedByUserID = (int)Reader["CreatedByUserID"];

                    }
                    else
                    {
                        IsFound = false;
                    }
                    Reader.Close();

                }
                catch (Exception ex)
                {
                    IsFound = false;

                    Console.WriteLine("\t\t\t Error in GetTestInfoByID\n" + ex.Message);
                }
                finally
                {
                    Connection.Close();
                }
            }
            return IsFound;
        }

        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();
            string Query = "Select * from Tests";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {

                try
                {
                    Connection.Open();
                    using (SqlDataAdapter Adapter = new SqlDataAdapter(Command))
                    {
                        Adapter.Fill(dt);
                    }

                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting all Tests: " + ex.Message);
                }

            }
            return dt;
        }

        public static bool GetLastTestByPersonAndLicenClassAndTestType(int PersonID , int LicenseClassID , int TestTypeID
                               , ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {

            bool IsFound = false;
            string Query = "SELECT TOP 1 Tests.TestAppointmentID, Tests.TestResult, Tests.Notes, Tests.CreatedByUserID " +
                "FROM Tests " +
                "INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID " +
                "INNER JOIN LocalDrivingLicenseApplications ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID " +
                "INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID " +
                "WHERE Applications.ApplicantPersonID = @PersonID " +
                "AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID " +
                "AND TestAppointments.TestTypeID = @TestTypeID " +
                "ORDER BY Tests.TestID DESC";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@PersonID", PersonID);
                Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                try
                {
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            IsFound = true;
                            TestAppointmentID = (int)Reader["TestAppointmentID"];
                            TestResult = (bool)Reader["TestResult"];
                            Notes = Reader["Notes"] == DBNull.Value ? string.Empty : (string)Reader["Notes"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    IsFound = false;
                    Console.WriteLine("\t\t\t Error in GetLastTestByPersonAndLicenClassAndTestType\n" + ex.Message);
                }
            }
            return IsFound;
        }

        public static int AddNewTest(int TestAppointmentID ,bool TestResult , string Notes , int CreatedByUserID)
        {
            int TestID = -1;
            string Query = "INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID) " +
                "VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID); " +
                "UPDATE TestAppointments SET IsLocked = 1 " +
                "WHERE TestAppointmentID = @TestAppointmentID; " +
                "SELECT SCOPE_IDENTITY();";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString)) 
            using (SqlCommand Command = new SqlCommand(Query,Connection))
            {
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                Command.Parameters.AddWithValue("@TestResult", TestResult);
                Command.Parameters.AddWithValue("@Notes", (object)Notes ?? DBNull.Value);
                Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                try
                {
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int ID))
                    {
                        TestID = ID;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error adding Test: " + ex.Message);
                }
            }

            return TestID;
        }

        public static bool UpdateTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            bool IsUpdate = false;
            string Query = "UPDATE Tests SET TestAppointmentID = @TestAppointmentID, TestResult = @TestResult, " +
                "Notes = @Notes, CreatedByUserID = @CreatedByUserID " +
                "WHERE TestAppointmentID = @TestAppointmentID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                Command.Parameters.AddWithValue("@TestResult", TestResult);
                Command.Parameters.AddWithValue("@Notes", (object)Notes ?? DBNull.Value);
                Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                try
                {
                    Connection.Open();
                    IsUpdate = Command.ExecuteNonQuery() > 0;

                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error updating Test: " + ex.Message);
                }
            }
            return IsUpdate;

        }

        public static byte GetPassedTestCount(int LocalDrivingLicanceApplicationID)
        {

            byte PassedTestCount = 0;
            string Query = "SELECT COUNT(TestAppointments.TestTypeID) " +
                "FROM Tests INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID " +
                "WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicanceApplicationID " +
                "AND Tests.TestResult = 1";

            using(SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query,Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicanceApplicationID", LocalDrivingLicanceApplicationID);

                try
                {
                    Connection.Open();
                    PassedTestCount = Convert.ToByte(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting Count Passed Test: " + ex.Message);
                }

            }
            return PassedTestCount;
        }



    }
}
