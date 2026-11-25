using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsLicenseData
    {

        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int licenseClassID, ref DateTime IssueDate
            , ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref byte IsActive, ref byte IssueReason, ref int CreateByUserID)
        {
            bool IsFound = false;
            string Query = "Select * From Licenses Where LicenseID =@LicenseID ";
            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@LicenseID", LicenseID);
                try
                {

                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {

                        if (!Reader.Read())
                            return false;

                        IsFound = true;
                        ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                        DriverID = Convert.ToInt32(Reader["DriverID"]);
                        licenseClassID = Convert.ToInt32(Reader["LicenseClass"]);
                        IssueDate = Convert.ToDateTime(Reader["IssueDate"]);
                        ExpirationDate = Convert.ToDateTime(Reader["ExpirationDate"]);
                        Notes = Reader["Notes"] == DBNull.Value ? string.Empty : Convert.ToString(Reader["Notes"]);
                        PaidFees = Convert.ToDecimal(Reader["PaidFees"]);
                        IsActive = Convert.ToByte(Reader["IsActive"]);
                        IssueReason = Convert.ToByte(Reader["IssueReason"] == DBNull.Value ? 0 : Reader["IssueReason"]);
                        CreateByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);

                    }
                }

                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetLicenseInfoByID: " + ex.Message);
                    IsFound = false;
                }

            }
            return IsFound;
        }


        public static bool GetLicenseInfoByApplicationID(int ApplicationID, ref int LicenseID,
    ref int DriverID, ref int LicenseClass, ref DateTime IssueDate,
    ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees,
    ref byte IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            string query = "SELECT * FROM Licenses WHERE ApplicationID = @ApplicationID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            LicenseID = Convert.ToInt32(reader["LicenseID"]);
                            DriverID = Convert.ToInt32(reader["DriverID"]);
                            LicenseClass = Convert.ToInt32(reader["LicenseClass"]);
                            IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                            ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                            Notes = reader["Notes"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Notes"]);
                            PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                            IsActive = Convert.ToByte(reader["IsActive"]);
                            IssueReason = Convert.ToByte(reader["IssueReason"] == DBNull.Value ? 0 : reader["IssueReason"]);
                            CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetLicenseInfoByApplicationID: " + ex.Message);
                    isFound = false;
                }
            }

            return isFound;
        }

        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();
             string query = "SELECT * FROM Licenses";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    adapter.Fill(dt);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetAllLicenses: " + ex.Message);
                }
            }
            return dt;
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
             string query = "SELECT Licenses.LicenseID, Licenses.ApplicationID, " +
                "LicenseClasses.ClassName, Licenses.IssueDate, Licenses.ExpirationDate, " +
                "Licenses.IsActive FROM Licenses INNER JOIN LicenseClasses " +
                "ON Licenses.LicenseClass = LicenseClasses.LicenseClassID " +
                "WHERE Licenses.DriverID = @DriverID " +
                "ORDER BY Licenses.IsActive DESC, Licenses.ExpirationDate DESC";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;
                try
                {
                    adapter.Fill(dt);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDriverLicenses: " + ex.Message);
                }
            }
            return dt;
        }

        public static int GetLicenseIDByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            string Query = "SELECT LicenseID FROM Licenses WHERE ApplicationID = @ApplicationID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                try
                {
                    Connection.Open();
                    object result = Command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        LicenseID = insertedID;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                }
            }
            return LicenseID;
        }

        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClassID,
          DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees,
          byte IsActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;

            const string query = "INSERT INTO Licenses " +
                "(ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, " +
                "PaidFees, IsActive, IssueReason, CreatedByUserID) " +
                "VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, " +
                "@Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID); " +
                "SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddLicenseParameters(command, ApplicationID, DriverID, LicenseClassID, IssueDate,
                    ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        LicenseID = insertedID;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in AddNewLicense: " + ex.Message);
                }
            }

            return LicenseID;
        }

        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
            DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees,
            byte IsActive, byte IssueReason, int CreatedByUserID)
        {
            
            
            string query = "UPDATE Licenses SET ApplicationID = @ApplicationID, DriverID = @DriverID, " +
                "LicenseClass = @LicenseClass, IssueDate = @IssueDate, ExpirationDate = @ExpirationDate, " +
                "Notes = @Notes, PaidFees = @PaidFees, IsActive = @IsActive, IssueReason = @IssueReason, " +
                "CreatedByUserID = @CreatedByUserID WHERE LicenseID = @LicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;
                AddLicenseParameters(command, ApplicationID, DriverID, LicenseClassID, IssueDate,
                    ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in UpdateLicense: " + ex.Message);
                    return false;
                }
            }
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            const string query = "SELECT TOP 1 Licenses.LicenseID FROM Licenses " +
                "INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID " +
                "WHERE Licenses.LicenseClass = @LicenseClassID " +
                "AND Drivers.PersonID = @PersonID AND Licenses.IsActive = 1";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                command.Parameters.Add("@LicenseClassID", SqlDbType.Int).Value = LicenseClassID;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? -1 : Convert.ToInt32(result);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetActiveLicenseIDByPersonID: " + ex.Message);
                    return -1;
                }
            }
        }

        public static bool DeactivateLicense(int LicenseID)
        {
            const string query = "UPDATE Licenses SET IsActive = 0 WHERE LicenseID = @LicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in DeactivateLicense: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool IsActiveLicense(int LicenseID)
        {
            const string query = "SELECT IsActive FROM Licenses WHERE LicenseID = @LicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return false;

                    return Convert.ToBoolean(result);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in IsActiveLicense: " + ex.Message);
                    return false;
                }
            }
        }
        public static bool ReleaseDetainedLicense(int LicenseID, int ReleasedByUserID,
            int ReleasedApplicationID)
        {
             
            string query = "UPDATE DetainedLicenses SET IsReleased = 1, " +
                "ReleasedDate = @ReleasedDate, ReleasedByUserID = @ReleasedByUserID, " +
                "ReleasedApplicationID = @ReleasedApplicationID " +
                "WHERE LicenseID = @LicenseID AND IsReleased = 0";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;
                command.Parameters.Add("@ReleasedDate", SqlDbType.DateTime).Value = DateTime.Now;
                command.Parameters.Add("@ReleasedByUserID", SqlDbType.Int).Value = ReleasedByUserID;
                command.Parameters.Add("@ReleasedApplicationID", SqlDbType.Int).Value = ReleasedApplicationID;

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in ReleaseDetainedLicense: " + ex.Message);
                    return false;
                }
            }
        }

        private static void AddLicenseParameters(SqlCommand command, int ApplicationID, int DriverID,
            int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, string Notes,
            decimal PaidFees, byte IsActive, byte IssueReason, int CreatedByUserID)
        {
            command.Parameters.Add("@ApplicationID", SqlDbType.Int).Value = ApplicationID;
            command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;
            command.Parameters.Add("@LicenseClass", SqlDbType.Int).Value = LicenseClassID;
            command.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = IssueDate;
            command.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate;
            command.Parameters.Add("@Notes", SqlDbType.NVarChar).Value =
                string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes;
            command.Parameters.Add("@PaidFees", SqlDbType.Decimal).Value = PaidFees;
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
            command.Parameters.Add("@IssueReason", SqlDbType.TinyInt).Value = IssueReason;
            command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;
        }
    }
}
