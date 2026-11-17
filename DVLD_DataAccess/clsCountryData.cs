using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsCountryData
    {

        public static DataTable GetAllCountries()
        {
            DataTable CountriesTable = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT CountryID, CountryName, CountryCode, FlagPath AS Flag FROM Countries";
            SqlCommand Command = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataAdapter Adapter = new SqlDataAdapter(Command);
                Adapter.Fill(CountriesTable);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetAllCountries: " + ex.Message);
               
            }
            finally
            {
                Connection.Close();
            }
            return CountriesTable;
        }

        public static bool GetCountryInfoByID(int CountryID, ref string CountryName, ref string CountryCode, ref string FlagPath)
        {

            
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "SELECT CountryName , CountryCode , FlagPath FROM Countries WHERE CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {

                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    CountryName = Reader["CountryName"].ToString();
                    CountryCode = Reader["CountryCode"].ToString();
                    FlagPath = Reader["FlagPath"].ToString();
                    Reader.Close();
                    return true;
                }

                Reader.Close();
                return false;   
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetCountryInfoByID: " + ex.Message);
                throw ex;
            }
            finally
            {
                Connection.Close();
            }
        }

        public static bool GetCountryInfoByName(string CountryName, ref int CountryID, ref string CountryCode, ref string FlagPath)
        {
            CountryID = 0;
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT CountryID , CountryCode , FlagPath FROM Countries WHERE CountryName = @CountryName";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    CountryID = Convert.ToInt32(Reader["CountryID"]);
                    CountryCode = Reader["CountryCode"].ToString();
                    FlagPath = Reader["FlagPath"].ToString();
                    Reader.Close();
                    return true;
                }
                else
                {
                    Reader.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetCountryInfoByName: " + ex.Message);
                throw ex;
            }
            finally
            {
                Connection.Close();
            }
        }
    }
}
