using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsApplicationData
    {
        public static bool GetApplicationInfoByID(int ApplicationID, ref int ApplicationPersonID,
             ref DateTime ApplicationDate, ref int ApplicationTypeID, ref byte ApplicationStatus 
            , ref DateTime LastStatusDate, ref decimal PaidFees ,ref int CreatedByUserID)

        {

            bool IsFound = false;
            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string Query = "SELECT ApplicantPersonID, ApplicationDate, ApplicationTypeID, " +
                               "ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID " +
                               "FROM Applications WHERE ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query,Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    try
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {

                                IsFound = true;
                                ApplicationPersonID = (int)Reader["ApplicantPersonID"];
                                ApplicationDate = (DateTime)Reader["ApplicationDate"];
                                ApplicationTypeID = (int)Reader["ApplicationTypeID"];
                                ApplicationStatus = (byte)Reader["ApplicationStatus"];
                                LastStatusDate = (DateTime)Reader["LastStatusDate"];
                                PaidFees = (decimal)Reader["PaidFees"];
                                CreatedByUserID = (int)Reader["CreatedByUserID"];

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetApplicationInfoByID: " + ex.Message);
                        IsFound = false;
                    }
                }
            }

            return IsFound;
                
        }

        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();
           

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string Query = "SELECT ApplicationID, ApplicationPersonID, ApplicationDate, " +
                          "ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID " +
                          "FROM Applications";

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
                        System.Diagnostics.Debug.WriteLine("Error in GetAllApplications: " + ex.Message);
                    }
                }
            }

            return dt;
        }

        public static int AddNewApplication(int ApplicantPersonID, DateTime ApplicationDate,
            int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate,
            decimal PaidFees, int CreatedByUserID)

        {

            int NewApplicationID = -1;


            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string Query = "INSERT INTO Applications " +
                          "(ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, " +
                          "LastStatusDate, PaidFees, CreatedByUserID) " +
                          "VALUES (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID, " +
                          "@ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID); " +
                          "SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                    Command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    Command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                    Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {

                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            NewApplicationID = id;
                        }

                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error adding new Application: " + ex.Message);
                    }
                }
            }

            return NewApplicationID;
        }

        public static bool UpdateApplication(int ApplicationID, int ApplicantPersonID,
            DateTime ApplicationDate, int ApplicationTypeID, byte ApplicationStatus,
            DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)

        {
            bool IsUpdated = false;


            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string Query = "UPDATE Applications SET ApplicantPersonID = @ApplicantPersonID, " +
                        "ApplicationDate = @ApplicationDate, ApplicationTypeID = @ApplicationTypeID, " +
                        "ApplicationStatus = @ApplicationStatus, LastStatusDate = @LastStatusDate, " +
                        "PaidFees = @PaidFees, CreatedByUserID = @CreatedByUserID " +
                        "WHERE ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                    Command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    Command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                    Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        Connection.Open();
                        IsUpdated = Command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error updating Application: " + ex.Message);
                    }
                }
            }

            return IsUpdated;
        }

        public static bool DeleteApplication(int ApplicationID)
        {

            bool IsDeleted = false;
            string Query = "DELETE FROM Applications WHERE ApplicationID = @ApplicationID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    try
                    {
                        Connection.Open();
                        IsDeleted = Command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error deleting Application: " + ex.Message);
                    }
                }
            }

            return IsDeleted;
        }

        public static bool IsApplicationExist(int ApplicationID)
        {

            bool IsExists = false;

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string Query = "SELECT Found= 1 FROM Applications WHERE ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    try
                    {

                        Connection.Open();
                        object Result = Command.ExecuteScalar();

                        if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                        {
                            IsExists = true;
                        }

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error checking if application exists: " + ex.Message);
                        IsExists = false;
                    }
                    finally
                    {
                        Connection.Close();
                    }
                }
            }
            return IsExists;
        }

        public static int GetActiveApplicationID(int PersonID, int ApplicationTypeID)
        {
            int activeApplicationID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {
                string query = "SELECT ApplicationID FROM Applications WHERE ApplicationPersonID = @PersonID AND ApplicationTypeID = @ApplicationTypeID AND ApplicationStatus = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    try
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            activeApplicationID = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return activeApplicationID;
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID , int ApplicationTypeID)
        {
            return (GetActiveApplicationID(PersonID, ApplicationTypeID) != -1);
        }

        public static int GetActiveApplicationIDForLicenseClass(int ApplicantPersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))

            {
                string query = @"SELECT ActiveApplicationID = Applications.ApplicationID
                                FROM Applications
                                INNER JOIN LocalDrivingLicenseApplications
                                ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                                WHERE ApplicantPersonID = @ApplicantPersonID
                                  AND ApplicationTypeID = @ApplicationTypeID
                                  AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                                  AND ApplicationStatus = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int foundApplicationID))
                        {
                            ActiveApplicationID = foundApplicationID;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return ActiveApplicationID;
        }

        public static bool UpdateStatus(int ApplicationID, short NewStatus)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
            {

                string query = @"UPDATE Applications 
                     SET ApplicationStatus = @NewStatus 
                     ,LastStatusDate =@LastStatusDate
                     WHERE ApplicationID = @ApplicationID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NewStatus", NewStatus);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }
            }

            return (rowsAffected > 0);
        }
    }
}
