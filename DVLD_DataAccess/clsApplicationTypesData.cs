using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsApplicationTypeData
    {

        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref decimal ApplicationFees)
        {
            bool IsFound = false;
            string ConnectionString = clsDataConnectionSettings.ConnectionString;
            string Query = "SELECT ApplicationTypeTitle, ApplicationFees FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";

            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    try
                    {
                        Connection.Open();
                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                                ApplicationTypeTitle = reader["ApplicationTypeTitle"].ToString();

                                
                                ApplicationFees = (decimal)reader["ApplicationFees"];
                            }
                        }  
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Error in GetApplicationTypeInfoByID: " + ex.Message);
                        IsFound = false;
                    }
                }
            }
            return IsFound;
        }

        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "Select * from ApplicationTypes";
            SqlCommand Command = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataAdapter dapter = new SqlDataAdapter(Command);
                dapter.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetAllApplicationTypes: " + ex.Message);

            }
            finally
            {
                Connection.Close();
            }
            return dt;


        }

        public static int AddNewApplicationType(string Title, decimal Fees)
        {
            int NewApplicationType = -1;
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "INSERT INTO ApplicationTypes (ApplicationTypeTitle, ApplicationFees) " +
                           "VALUES (@Title, @Fees); " +
                           "SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            
            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Fees", Fees);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                {
                    NewApplicationType = id;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error adding new ApplicationType: " + ex.Message);
                NewApplicationType = -1;
            }
            finally
            {
                Connection.Close();
            }
            return NewApplicationType;
        }

        public static bool UpdateApplicationType(int ApplicationTypeID, string Title, decimal Fees)
        {
            bool IsUpdate = false;
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "UPDATE ApplicationTypes SET ApplicationTypeTitle = @Title, ApplicationFees = @Fees " +
                           "WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

          
            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Fees", Fees);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);  

            try
            {
                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();

                IsUpdate = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error Update ApplicationType: " + ex.Message);
                IsUpdate = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsUpdate;
        }


    }
}
