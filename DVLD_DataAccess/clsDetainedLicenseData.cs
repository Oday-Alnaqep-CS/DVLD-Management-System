using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsDetainedLicenseData
    {

        public static bool GetDetainedLicenseInfoByID(int DetainID,ref int LicenseID, ref DateTime DetainDate, ref decimal FineFees,
            ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleasedDate,ref int ReleasedByUserID, ref int ReleasedApplicationID)
        {
           

            string query = "SELECT * FROM DetainedLicenses WHERE DetainID = @DetainID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@DetainID", SqlDbType.Int).Value = DetainID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ReadDetainedLicense(reader, ref LicenseID, ref DetainDate, ref FineFees,ref CreatedByUserID, ref IsReleased, ref ReleasedDate,
                                            ref ReleasedByUserID, ref ReleasedApplicationID);
                        return true;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDetainedLicenseInfoByID: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool GetDetainedLicenseInfoByLicenseID(int LicenseID,ref int DetainID, ref DateTime DetainDate, ref decimal FineFees,
            ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleasedDate,ref int ReleasedByUserID, ref int ReleasedApplicationID)
        {

            string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        DetainID = Convert.ToInt32(reader["DetainID"]);
                        ReadDetainedLicense(reader, ref LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleasedDate,
                                            ref ReleasedByUserID, ref ReleasedApplicationID);
                        return true;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDetainedLicenseInfoByLicenseID: " + ex.Message);
                    return false;
                }
            }
        }

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable detainedLicenses = new DataTable();
            string query = "SELECT * FROM DetainedLicenses_View ORDER BY DetainDate DESC";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    adapter.Fill(detainedLicenses);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetAllDetainedLicenses: " + ex.Message);
                }
            }

            return detainedLicenses;
        }

        public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID)
        {
             string query = "INSERT INTO DetainedLicenses " +
                "(LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased) " +
                "VALUES (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, 0); " +
                "SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;
                command.Parameters.Add("@DetainDate", SqlDbType.DateTime).Value = DetainDate;
                command.Parameters.Add("@FineFees", SqlDbType.Real).Value = FineFees;
                command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int detainID))
                        return detainID;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in AddNewDetainedLicense: " + ex.Message);
                }
            }

            return -1;
        }

        public static bool UpdateDetainedLicense(int DetainID, int LicenseID,DateTime DetainDate, decimal FineFees, int CreatedByUserID)
        {
             string query = "UPDATE DetainedLicenses SET LicenseID = @LicenseID, " +
                "DetainDate = @DetainDate, FineFees = @FineFees, " +
                "CreatedByUserID = @CreatedByUserID WHERE DetainID = @DetainID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@DetainID", SqlDbType.Int).Value = DetainID;
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;
                command.Parameters.Add("@DetainDate", SqlDbType.DateTime).Value = DetainDate;
                command.Parameters.Add("@FineFees", SqlDbType.Real).Value = FineFees;
                command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in UpdateDetainedLicense: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool ReleaseDetainedLicense(int DetainID,int ReleasedByUserID, int ReleasedApplicationID)
        {
             string query = "UPDATE DetainedLicenses SET IsReleased = 1, " +
                "ReleasedDate = @ReleasedDate, ReleasedByUserID = @ReleasedByUserID, " +
                "ReleasedApplicationID = @ReleasedApplicationID " +
                "WHERE DetainID = @DetainID AND IsReleased = 0";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@DetainID", SqlDbType.Int).Value = DetainID;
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

        public static bool IsLicenseDetained(int LicenseID)
        {
             string query = "SELECT COUNT(1) FROM DetainedLicenses " +
                "WHERE LicenseID = @LicenseID AND IsReleased = 0";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseID", SqlDbType.Int).Value = LicenseID;

                try
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in IsLicenseDetained: " + ex.Message);
                    return false;
                }
            }
        }

        private static void ReadDetainedLicense(SqlDataReader reader,ref int LicenseID, ref DateTime DetainDate, ref decimal FineFees,
            ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleasedDate,ref int ReleasedByUserID, ref int ReleasedApplicationID)
        {
            LicenseID = Convert.ToInt32(reader["LicenseID"]);
            DetainDate = Convert.ToDateTime(reader["DetainDate"]);
            FineFees = Convert.ToDecimal(reader["FineFees"]);
            CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
            IsReleased = Convert.ToBoolean(reader["IsReleased"]);
            ReleasedDate = reader["ReleasedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["ReleasedDate"]);
            ReleasedByUserID = reader["ReleasedByUserID"] == DBNull.Value ? -1 : Convert.ToInt32(reader["ReleasedByUserID"]);
            ReleasedApplicationID = reader["ReleasedApplicationID"] == DBNull.Value ? -1 : Convert.ToInt32(reader["ReleasedApplicationID"]);
        } 

    }
}
