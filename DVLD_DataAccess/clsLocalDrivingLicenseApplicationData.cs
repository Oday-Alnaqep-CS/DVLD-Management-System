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

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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
            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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

            using (SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString))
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



    }
}
