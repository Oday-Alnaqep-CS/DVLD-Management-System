using System;
using System.Data.SqlClient;
using System.Data;
using DVLD_DataAccess;

namespace DataAccessLayer
{
    public static class clsLicenseClassData
    {
        public static DataTable GetAllLicenseClass()
        {
            DataTable dt = new DataTable();
            const string query = "SELECT LicenseClassID, ClassName, ClassFees, MinimumAllowedAge, " +
                                 "ClassDescription, DefaultValidityLength FROM LicenseClasses";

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
                    System.Diagnostics.Debug.WriteLine("Error in GetAllLicenseClass: " + ex.Message);
                }
            }
            return dt;
        }

        public static bool GetLicenseClassInfoByID(int LicenseClassID, ref string ClassName,ref string ClassDescription, ref short MinimumAllowedAge,
            ref short DefaultValidityLength, ref decimal ClassFees)
        {
            const string query = "SELECT ClassName, ClassDescription, MinimumAllowedAge, " +
                                 "DefaultValidityLength, ClassFees FROM LicenseClasses " +
                                 "WHERE LicenseClassID = @LicenseClassID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseClassID", SqlDbType.Int).Value = LicenseClassID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        ClassName = reader["ClassName"].ToString();
                        ClassDescription = reader["ClassDescription"].ToString();
                        MinimumAllowedAge = Convert.ToInt16(reader["MinimumAllowedAge"]);
                        DefaultValidityLength = Convert.ToInt16(reader["DefaultValidityLength"]);
                        ClassFees = Convert.ToDecimal(reader["ClassFees"]);
                        return true;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetLicenseInfoByID: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool GetLicenseClassInfoByClassName(string ClassName, ref int LicenseClassID, ref string ClassDescription, ref short MinimumAllowedAge,
            ref short DefaultValidityLength, ref decimal ClassFees)
        {
            const string query = "SELECT LicenseClassID, ClassDescription, MinimumAllowedAge, " +
                                 "DefaultValidityLength, ClassFees FROM LicenseClasses " +
                                 "WHERE ClassName = @ClassName";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ClassName", ClassName);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        LicenseClassID =(int)reader["LicenseClassID"];
                        ClassDescription = reader["ClassDescription"].ToString();
                        MinimumAllowedAge = Convert.ToInt16(reader["MinimumAllowedAge"]);
                        DefaultValidityLength = Convert.ToInt16(reader["DefaultValidityLength"]);
                        ClassFees = Convert.ToDecimal(reader["ClassFees"]);
                        return true;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetLicenseInfoByID: " + ex.Message);
                    return false;
                }
            }
        }

        public static int AddNewLicenseClass(string ClassName, string ClassDescription,
            short MinimumAllowedAge, short DefaultValidityLength, decimal ClassFees)
        {
            const string query = "INSERT INTO LicenseClasses " +
                                 "(ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees) " +
                                 "VALUES (@ClassName, @ClassDescription, @MinimumAllowedAge, " +
                                 "@DefaultValidityLength, @ClassFees); SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddLicenseClassParameters(command, ClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? -1 : Convert.ToInt32(result);
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in AddNewLicenseClass: " + ex.Message);
                    return -1;
                }
            }
        }

        public static bool UpdateLicenseClass(int LicenseClassID, string ClassName,
            string ClassDescription, short MinimumAllowedAge, short DefaultValidityLength, decimal ClassFees)
        {
            const string query = "UPDATE LicenseClasses SET ClassName = @ClassName, " +
                                 "ClassDescription = @ClassDescription, MinimumAllowedAge = @MinimumAllowedAge, " +
                                 "DefaultValidityLength = @DefaultValidityLength, ClassFees = @ClassFees " +
                                 "WHERE LicenseClassID = @LicenseClassID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddLicenseClassParameters(command, ClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);
                command.Parameters.Add("@LicenseClassID", SqlDbType.Int).Value = LicenseClassID;

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in UpdateLicenseClass: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool DeleteLicenseClass(int LicenseClassID)
        {
            const string query = "DELETE FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";

            using (SqlConnection connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LicenseClassID", SqlDbType.Int).Value = LicenseClassID;

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in DeleteLicenseClass: " + ex.Message);
                    return false;
                }
            }
        }

        private static void AddLicenseClassParameters(SqlCommand command, string ClassName,
            string ClassDescription, short MinimumAllowedAge, short DefaultValidityLength, decimal ClassFees)
        {
            command.Parameters.Add("@ClassName", SqlDbType.NVarChar, 100).Value = ClassName;
            command.Parameters.Add("@ClassDescription", SqlDbType.NVarChar, -1).Value =
                (object)ClassDescription ?? DBNull.Value;
            command.Parameters.Add("@MinimumAllowedAge", SqlDbType.SmallInt).Value = MinimumAllowedAge;
            command.Parameters.Add("@DefaultValidityLength", SqlDbType.SmallInt).Value = DefaultValidityLength;
            command.Parameters.Add("@ClassFees", SqlDbType.Decimal).Value = ClassFees;
        }
    }
}
