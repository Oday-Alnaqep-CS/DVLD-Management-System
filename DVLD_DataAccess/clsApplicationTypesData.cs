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

        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref float ApplicationFees)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "Select * from ApplicationTypes Where ApplicationTypeID =@ApplicationTypeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = (float)reader["ApplicationFees"];
                    reader.Close();

                }
                IsFound = false;
                reader.Close();

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetApplicationTypeInfoByID: " + ex.Message);
                throw ex;
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }

        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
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

        public static int AddNewApplicationType(string Title, float Fees)
        {
            int NewApplicationType = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "INSERT into ApplicationTypes (ApplicationTypeTitle,ApplicationFees)" +
                                "Values (@Title,@Fees);" +
                                "SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicationTypeTitle", Title);
            Command.Parameters.AddWithValue("@ApplicationFees", Fees);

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
                Console.WriteLine("Error adding new ApplicationType: " + ex.Message);
                NewApplicationType = -1;
            }
            finally
            {
                Connection.Close();
            }
            return NewApplicationType;

        }

        public static bool UpdateApplicationType(int ApplicationTypeID, string Title, float Fees)
        {
            bool IsUpdate = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "Update ApplicationTypes SET ApplicationTypeTitle = @Title, ApplicationFees =@Fees Where ApplicationTypeID =@ApplicationTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicationTypeTitle", Title);
            Command.Parameters.AddWithValue("@ApplicationFees", Fees);

            try
            {
                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();

                IsUpdate = rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Update ApplicationType: " + ex.Message);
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
