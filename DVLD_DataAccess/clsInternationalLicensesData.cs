using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsInternationalLicensesData
    {

        public static bool GetInternationallicenseInfoByID(int InternationalID , ref int ApplicationID, ref int DriverID, 
               ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate , ref DateTime ExpirationDate,
               ref bool IsActive,ref int CreatedByUserID)
        {
             string query = "SELECT * FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalID);

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                        DriverID = Convert.ToInt32(reader["DriverID"]);
                        IssuedUsingLocalLicenseID = Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);
                        IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                        ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                        IsActive = Convert.ToBoolean(reader["IsActive"]);
                        CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);

                        return true;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetInternationallicenseInfoByID: " + ex.Message);
                    return false;
                }
            }
        }

        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dataTable = new DataTable();
            string query = "SELECT * FROM InternationalLicenses";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    adapter.Fill(dataTable);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetAllInternationalLicenses: " + ex.Message);
                }
            }

            return dataTable;
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            DataTable dataTable = new DataTable();
             string query = "SELECT * FROM InternationalLicenses " +
                                 "WHERE DriverID = @DriverID " +
                                 "ORDER BY IsActive DESC, ExpirationDate DESC";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;

                try
                {
                    adapter.Fill(dataTable);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDriverInternationalLicenses: " + ex.Message);
                }
            }

            return dataTable;
        }

        public static int AddNewInternationalLicense(int ApplicationID, int DriverID,
            int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
            bool IsActive, int CreatedByUserID)
        {
            string query = "Update InternationalLicenses Set IsActive =0 " +
                "where DriverID =@DriverID; " +
                "INSERT INTO InternationalLicenses " +
                "(ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, " +
                "ExpirationDate, IsActive, CreatedByUserID) " +
                "VALUES (@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, " +
                "@ExpirationDate, @IsActive, @CreatedByUserID); " +
                "SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddInternationalLicenseParameters(command, ApplicationID, DriverID,
                    IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? -1 : Convert.ToInt32(result);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in AddNewInternationalLicense: " + ex.Message);
                    return -1;
                }
            }
        }

        public static bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID,
            int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
            bool IsActive, int CreatedByUserID)

        {
             string query = "UPDATE InternationalLicenses SET ApplicationID = @ApplicationID, " +
                "DriverID = @DriverID, IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID, " +
                "IssueDate = @IssueDate, ExpirationDate = @ExpirationDate, IsActive = @IsActive, " +
                "CreatedByUserID = @CreatedByUserID " +
                "WHERE InternationalLicenseID = @InternationalLicenseID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@InternationalLicenseID", SqlDbType.Int).Value = InternationalLicenseID;
                AddInternationalLicenseParameters(command, ApplicationID, DriverID,
                    IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in UpdateInternationalLicense: " + ex.Message);
                    return false;
                }
            }
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
              string query = "SELECT TOP 1 InternationalLicenseID " +
                "FROM InternationalLicenses " +
                "WHERE DriverID = @DriverID AND IsActive = 1 " +
                "and GetDate() between IssueDate and ExpirationDate " +
                "ORDER BY ExpirationDate DESC";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? -1 : Convert.ToInt32(result);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetActiveInternationalLicenseIDByDriverID: " + ex.Message);
                    return -1;
                }
            }
        }

        private static void AddInternationalLicenseParameters(SqlCommand command, int ApplicationID,
            int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
            bool IsActive, int CreatedByUserID)
        {
            command.Parameters.Add("@ApplicationID", SqlDbType.Int).Value = ApplicationID;
            command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;
            command.Parameters.Add("@IssuedUsingLocalLicenseID", SqlDbType.Int).Value = IssuedUsingLocalLicenseID;
            command.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = IssueDate;
            command.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate;
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
            command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;
        }
    }
}
