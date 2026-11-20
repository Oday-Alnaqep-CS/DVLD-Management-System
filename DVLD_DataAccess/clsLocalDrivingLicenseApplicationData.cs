using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLocalDrivingLicenseApplicationData
    {

        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID , ref int LicenseClassID)
        {
            bool IsFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {
                string Query = "Select * From LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                using (SqlCommand Command = new SqlCommand(Query,Connection))
                {
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                    try
                    {
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if(Reader.Read())
                            {
                                IsFound = true;
                                ApplicationID = (int)Reader["ApplicationID"];
                                LicenseClassID = (int)Reader["LicenseClassID"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetLocalDrivingLicenseApplicationInfoByID: " + ex.Message);
                        IsFound = false;
                    }
                }
              
            }

            return IsFound;
        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID ,ref int LocalDrivingLicenseApplicationID, ref int LicenseClassID)
        {
            bool IsFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {
                string Query = "Select * From LocalDrivingLicenseApplications Where ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query,Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    try
                    {
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if(Reader.Read())
                            {
                                IsFound = true;
                                LocalDrivingLicenseApplicationID = (int)Reader["LocalDrivingLicenseApplicationID"];
                                LicenseClassID = (int)Reader["LicenseClassID"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetLocalDrivingLicenseApplicationInfoByApplicationID: " + ex.Message);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {

                string Query = "Select * From LocalDrivingLicenseApplications_View order By ApplicationDate Desc";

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
                        System.Diagnostics.Debug.WriteLine("Error in GetAllLocalDrivingLicenseApplications: " + ex.Message);
                    }
                }
            }
            return dt;
        }

        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {

            int NewLDLApplication = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {
                string Query = "INSERT INTO LocalDrivingLicenseApplications (ApplicationID, LicenseClassID) "
                    + "VALUES (@ApplicationID, @LicenseClassID); "
                    + "SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query,Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if(result != null && int.TryParse(result.ToString(),out int id))
                        {
                            NewLDLApplication = id;
                        }

                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in AddNewLocalDrivingLicenseApplication: " + ex.Message);
                    }

                }
                return NewLDLApplication;
            }
        }

        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,  int ApplicationID,  int LicenseClassID)
        {
            bool IsUpdated = false;
            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {

                string Query = "Update LocalDrivingLicenseApplications set ApplicationID = @ApplicationID ," +
                    "LicenseClassID = @LicenseClassID Where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID";

                using (SqlCommand Command = new SqlCommand(Query,Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                    try
                    {
                        Connection.Open();
                        IsUpdated = Command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error updating LocalDrivingLicenseApplication: " + ex.Message);
                    }
                }
            }
            return IsUpdated;
        }

        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {

            bool IsDeleted = false;
            string Query = "DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            {

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                    try
                    {
                        Connection.Open();
                        IsDeleted = Command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error deleting LocalDrivingLicenseApplications: " + ex.Message);
                    }
                }
            }

            return IsDeleted;
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsPass = false;
            string Query = "SELECT CASE WHEN EXISTS (" +
                           "SELECT 1 FROM Tests " +
                           "INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID " +
                           "WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestAppointments.TestTypeID = @TestTypeID " +
                           "AND Tests.TestResult = 1) THEN 1 ELSE 0 END";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    IsPass = Convert.ToBoolean(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in DoesPassTestType: " + ex.Message);
                }
            }

            return IsPass;
        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsAttend = false;
            string Query = "SELECT CASE WHEN EXISTS (" +
                           "SELECT 1 FROM TestAppointments " +
                           "INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID " +
                           "WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestAppointments.TestTypeID = @TestTypeID) THEN 1 ELSE 0 END";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    IsAttend = Convert.ToBoolean(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in DoesAttendTestType: " + ex.Message);
                }
            }

            return IsAttend;
        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrials = 0;
            string Query = "SELECT COUNT(*) FROM TestAppointments " +
                           "INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID " +
                           "WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestAppointments.TestTypeID = @TestTypeID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    TotalTrials = Convert.ToByte(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in TotalTrialsPerTest: " + ex.Message);
                }
            }

            return TotalTrials;
        }

        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsThereAnActiveTest = false;
            string Query = "SELECT CASE WHEN EXISTS (" +
                           "SELECT 1 FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID " +
                           "AND IsLocked = 0) THEN 1 ELSE 0 END";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    IsThereAnActiveTest = Convert.ToBoolean(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in IsThereAnActiveScheduledTest: " + ex.Message);
                }
            }

            return IsThereAnActiveTest;
        }



    }
}
