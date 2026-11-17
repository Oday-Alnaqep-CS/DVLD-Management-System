using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsTestTypesData
    {
        public static bool GetTestTypeInfoByID(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestTypeFees)
        {
            bool IsFound = false;
            string ConnectionString = clsDataConnectionSettings.ConnectionString;
            string Query = "SELECT TestTypeTitle, TestTypeDescription, TestTypeFees FROM TestTypes WHERE TestTypeID = @TestTypeID";

            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        Connection.Open();
                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                                TestTypeTitle = reader["TestTypeTitle"].ToString();
                                TestTypeDescription = reader["TestTypeDescription"].ToString();
                                TestTypeFees = (decimal)reader["TestTypeFees"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetTestTypeInfoByID: " + ex.Message);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }

        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            string ConnectionString = clsDataConnectionSettings.ConnectionString;
            string Query = "SELECT * FROM TestTypes";

            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    try
                    {
                        Connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(Command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetAllTestTypes: " + ex.Message);
                    }
                }
            }
            return dt;
        }

        public static int AddNewTestType(string Title, string Description, decimal Fees)
        {
            int NewTestType = -1;
            string ConnectionString = clsDataConnectionSettings.ConnectionString;
            string Query = "INSERT INTO TestTypes (TestTypeTitle, TestTypeDescription, TestTypeFees) " +
                           "VALUES (@Title, @Description, @Fees); " +
                           "SELECT SCOPE_IDENTITY();";

            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@Title", Title);
                    Command.Parameters.AddWithValue("@Description", Description);
                    Command.Parameters.AddWithValue("@Fees", Fees);

                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            NewTestType = id;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error adding new TestType: " + ex.Message);
                    }
                }
            }
            return NewTestType;
        }

        public static bool UpdateTestType(int TestTypeID, string Title, string Description, decimal Fees)
        {
            bool IsUpdate = false;
            string ConnectionString = clsDataConnectionSettings.ConnectionString;
            string Query = "UPDATE TestTypes SET TestTypeTitle = @Title, TestTypeDescription = @Description, " +
                           "TestTypeFees = @Fees WHERE TestTypeID = @TestTypeID";

            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@Title", Title);
                    Command.Parameters.AddWithValue("@Description", Description);
                    Command.Parameters.AddWithValue("@Fees", Fees);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        IsUpdate = rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error updating TestType: " + ex.Message);
                        IsUpdate = false;
                    }
                }
            }
            return IsUpdate;
        }
    }
}