using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentData
    {

        static public bool GetTestAppointmentByTestAppointmentID(int TestAppointmentID, ref int LocalDrivingLiceseApplicationID, ref int RetakeTestApplicationID,  ref DateTime AppointmentDate, ref decimal PaidFees,
            ref int CreatedByUserID,ref int TestTypeID, ref bool IsLocked)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            {
                string query = "select LocalDrivingLicenseApplicationID, RetakeTestApplicationID,PaidFees," +
                    "IsLocked ,AppointmentDate , CreatedByUserID,TestTypeID from TestAppointments where TestAppointmentID=@TestAppointmentID;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("TestAppointmentID", TestAppointmentID);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            isFound = true;

                            LocalDrivingLiceseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                            RetakeTestApplicationID = reader["RetakeTestApplicationID"] == DBNull.Value ? RetakeTestApplicationID = -1 : RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                            AppointmentDate = (DateTime)reader["AppointmentDate"];
                            PaidFees = (decimal)reader["PaidFees"];
                            IsLocked = (bool)reader["IsLocked"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            TestTypeID = (int)reader["TestTypeID"];
                        }
                        else
                        {
                            isFound = false;
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    
                            Console.WriteLine("\t\t\t Error in GetTestAppointmentByTestAppointmentID\n" + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return isFound;
        }

        public static int AddNewTestAppointment(int LocalDrivingLiceseApplicationID,   int RetakeTestApplicationID,   DateTime AppointmentDate,   decimal PaidFees,
              int CreatedByUserID,   int TestTypeID,  bool IsLocked)
        {

            int TestAppointmentID = -1;
            string Query = "INSERT INTO TestAppointments " +
                "(LocalDrivingLicenseApplicationID, RetakeTestApplicationID, AppointmentDate, PaidFees, " +
                "CreatedByUserID, TestTypeID, IsLocked) " +
                "VALUES (@LocalDrivingLicenseApplicationID, @RetakeTestApplicationID, @AppointmentDate, " +
                "@PaidFees, @CreatedByUserID, @TestTypeID, @IsLocked); " +
                "SELECT SCOPE_IDENTITY();";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLiceseApplicationID);
                Command.Parameters.AddWithValue("@RetakeTestApplicationID",
                    RetakeTestApplicationID == -1 ? (object)DBNull.Value : RetakeTestApplicationID);
                Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                Command.Parameters.AddWithValue("@IsLocked", IsLocked);

                try
                {
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int ID))
                    {
                        TestAppointmentID = ID;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error adding TestAppointment: " + ex.Message);
                }
            }

            return TestAppointmentID;
        }

        public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID,DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID,
            bool IsLocked, int RetakeTestApplicationID)
        {
            bool IsUpdated = false;
            string Query = "UPDATE TestAppointments SET TestTypeID = @TestTypeID, " +
                           "AppointmentDate = @AppointmentDate, PaidFees = @PaidFees, " +
                           "CreatedByUserID = @CreatedByUserID, IsLocked = @IsLocked, " +
                           "RetakeTestApplicationID = @RetakeTestApplicationID " +
                           "WHERE TestAppointmentID = @TestAppointmentID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                Command.Parameters.AddWithValue("@IsLocked", IsLocked);
                Command.Parameters.AddWithValue("@RetakeTestApplicationID",
                    RetakeTestApplicationID == -1 ? (object)DBNull.Value : RetakeTestApplicationID);
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                try
                {
                    Connection.Open();
                    IsUpdated = Command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error updating TestAppointment: " + ex.Message);
                }
            }

            return IsUpdated;
        }

        public static bool LockTestAppointment(int TestAppointmentID, bool IsLocked)
        {
            bool IsUpdated = false;
            string Query = "UPDATE TestAppointments SET IsLocked = @IsLocked " +
                           "WHERE TestAppointmentID = @TestAppointmentID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@IsLocked", IsLocked);
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                try
                {
                    Connection.Open();
                    IsUpdated = Command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error locking TestAppointment: " + ex.Message);
                }
            }

            return IsUpdated;
        }

        public static int GetMaxTestTypeID(int LocalDrivingLicenseApplicationID)
        {
            int MaxTestTypeID = -1;
            string Query = "SELECT ISNULL(MAX(TestTypeID), -1) FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                try
                {
                    Connection.Open();
                    MaxTestTypeID = Convert.ToInt32(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting maximum TestTypeID: " + ex.Message);
                }
            }

            return MaxTestTypeID;
        }

        public static bool IsThereAnActiveAppointment(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsActive = false;
            string Query = "SELECT CASE WHEN EXISTS (" +
                           "SELECT 1 FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID AND IsLocked = 0) THEN 1 ELSE 0 END";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    IsActive = Convert.ToBoolean(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error checking active TestAppointment: " + ex.Message);
                }
            }

            return IsActive;
        }

        public static bool IsNotTestAppointmentLockedByTestAppointmentID(int TestAppointmentID)
        {
            bool IsNotLocked = false;
            string Query = "SELECT IsLocked FROM TestAppointments " +
                           "WHERE TestAppointmentID = @TestAppointmentID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                try
                {
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    IsNotLocked = Result != null && Result != DBNull.Value && !Convert.ToBoolean(Result);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error checking TestAppointment lock: " + ex.Message);
                }
            }

            return IsNotLocked;
        }

        public static DataTable GetTestAppointmentPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable dt = new DataTable();
            string Query = "SELECT TestAppointmentID,AppointmentDate,PaidFees,IsLocked FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID ORDER BY AppointmentDate";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    SqlDataReader reader = Command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting TestAppointments per test: " + ex.Message);
                }
            }

            return dt;
        }

        public static int GetTrialNumber(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            int TrialNumber = 1;
            string Query = "SELECT COUNT(*) + 1 FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    TrialNumber = Convert.ToInt32(Command.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting trial number: " + ex.Message);
                }
            }

            return TrialNumber;
        }

        public static int GetTrailNumber(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return GetTrialNumber(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public static DataTable GetAllTestAppointments()
        {
            DataTable dt = new DataTable();
            string Query = "SELECT * FROM TestAppointments_View ORDER BY AppointmentDate DESC";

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
                    System.Diagnostics.Debug.WriteLine("Error getting all TestAppointments: " + ex.Message);
                }
            }

            return dt;
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable dt = new DataTable();
            string Query = "select LocalDrivingLicenseApplicationID, RetakeTestApplicationID,PaidFees," +
                    "IsLocked ,AppointmentDate , CreatedByUserID,TestTypeID from TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID ORDER BY AppointmentDate DESC";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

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
                    System.Diagnostics.Debug.WriteLine("Error getting application TestAppointments: " + ex.Message);
                }
            }

            return dt;
        }

        public static bool GetLastTestAppointment(int LocalDrivingLicenseApplicationID, int TestTypeID,
            ref int TestAppointmentID, ref DateTime AppointmentDate, ref decimal PaidFees,
            ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool IsFound = false;
            string Query = "SELECT TOP 1 TestAppointmentID, AppointmentDate, PaidFees, CreatedByUserID, " +
                           "IsLocked, RetakeTestApplicationID FROM TestAppointments " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID " +
                           "AND TestTypeID = @TestTypeID ORDER BY TestAppointmentID DESC";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            IsFound = true;
                            TestAppointmentID = Convert.ToInt32(Reader["TestAppointmentID"]);
                            AppointmentDate = Convert.ToDateTime(Reader["AppointmentDate"]);
                            PaidFees = Convert.ToDecimal(Reader["PaidFees"]);
                            CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                            IsLocked = Convert.ToBoolean(Reader["IsLocked"]);
                            RetakeTestApplicationID = Reader["RetakeTestApplicationID"] == DBNull.Value ? -1 : Convert.ToInt32(Reader["RetakeTestApplicationID"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting last TestAppointment: " + ex.Message);
                }
            }

            return IsFound;
        }

        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = -1;
            string Query = "SELECT TestID FROM Tests WHERE TestAppointmentID = @TestAppointmentID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                try
                {
                    Connection.Open();
                    object Result = Command.ExecuteScalar();

                    if (Result != null && Result != DBNull.Value)
                    {
                        TestID = Convert.ToInt32(Result);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting TestID: " + ex.Message);
                }
            }

            return TestID;
        }
    }
}
