using Microsoft.SqlServer.Server;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsPersonData
    {
        public static bool GetPersonByID(int PersonID, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref string NationalNo, ref DateTime DateOfBirth, ref byte Gender,
            ref string Phone, ref string Email, ref string Address, ref int NationalityCountryID, ref string ImagePath)

        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
 
            
            string Query = "SELECT * FROM People WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    NationalNo = (string)Reader["NationalID"];  
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];

                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = (byte)Reader["Gender"];
                    Phone = (string)Reader["Phone"];

                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "";
                    Address = (string)Reader["Address"];
                    NationalityCountryID = (int)Reader["NationalityCountryID"];

                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "";

                }
                else
                {
                    IsFound = false;
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving person by ID: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetPersonByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref byte Gender,
            ref string Phone, ref string Email, ref string Address, ref int NationalityCountryID, ref string ImagePath)

        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

             
            string Query = "SELECT * FROM People WHERE NationalID = @NationalNo";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {

                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];

                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = (byte)Reader["Gender"];
                    Phone = (string)Reader["Phone"];

                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "";
                    Address = (string)Reader["Address"];
                    NationalityCountryID = (int)Reader["NationalityCountryID"];

                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "";
                }
                else
                {
                    IsFound = false;
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving person by NationalNo: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, byte Gender,
            string Phone, string Email, string Address, int NationalityCountryID, string ImagePath)

        {

            int NewPersonID = -1;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "INSERT INTO People (NationalID, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Phone, Email, Address, NationalityCountryID, ImagePath) " +
                           "VALUES (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gender, @Phone, @Email, @Address, @NationalityCountryID, @ImagePath); " +
                           "SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);
            Command.Parameters.AddWithValue("@ThirdName", (object)ThirdName ?? DBNull.Value);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            Command.Parameters.AddWithValue("@ImagePath", (object)ImagePath ?? DBNull.Value);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                {
                    NewPersonID = id;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new person: " + ex.Message);
                NewPersonID = -1;
            }
            finally
            {
                Connection.Close();
            }
            return NewPersonID;
        }

        public static bool UpdatePerson(int PersonID, string FirstName, string SecondName,
            string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth, byte Gender,
            string Phone, string Email, string Address, int NationalityCountryID, string ImagePath)

        {
            bool IsUpdated = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "UPDATE People SET NationalID = @NationalNo, FirstName = @FirstName, SecondName = @SecondName, " +
                           "ThirdName = @ThirdName, LastName = @LastName, DateOfBirth = @DateOfBirth, Gender = @Gender, " +
                           "Phone = @Phone, Email = @Email, Address = @Address, NationalityCountryID = @NationalityCountryID, " +
                           "ImagePath = @ImagePath WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);
            Command.Parameters.AddWithValue("@ThirdName", (object)ThirdName ?? DBNull.Value);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            Command.Parameters.AddWithValue("@ImagePath", (object)ImagePath ?? DBNull.Value);

            try
            {

                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();
                IsUpdated = rowsAffected > 0;


            }
            catch (Exception ex)
            {

                Console.WriteLine("Error updating person: " + ex.Message);
                IsUpdated = false;

            }
            finally
            {
                Connection.Close();
            }
            return IsUpdated;
        }

        public static bool DeletePerson(int PersonID)
        {

            bool IsDeleted = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "DELETE FROM People WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {

                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();
                IsDeleted = rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting person: " + ex.Message);
                IsDeleted = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsDeleted;
        }

        public static DataTable GetAllPersons()
        {

            DataTable PeopleTable = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT People.PersonID AS [Person ID], People.NationalID AS [National No], People.FirstName AS [First Name], People.SecondName AS [Second Name], " +
            "ISNULL(People.ThirdName, 'N/A') AS [Third Name], People.LastName AS [Last Name], " +
            "People.DateOfBirth AS [Date of Birth], " +
            "CASE " +
            "WHEN People.Gender = 0 THEN 'Male' ELSE 'Female' END AS Gender, " +
            "People.Phone AS Phone, People.Email AS Email, People.Address AS Address, People.NationalityCountryID AS Nationality, " +
            "Countries.CountryName AS [Country Name], People.ImagePath AS [Image Path] " +
            "FROM People INNER JOIN Countries ON People.NationalityCountryID = Countries.CountryID " +
            "ORDER BY People.PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();
                SqlDataAdapter Adapter = new SqlDataAdapter(Command);
                Adapter.Fill(PeopleTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving all people: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return PeopleTable;
            }

        public static bool IsPersonExist(string NationalNo)
        {

            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "SELECT Found= 1 FROM People WHERE NationalID = @NationalNo";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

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
                Console.WriteLine("Error checking if person exists: " + ex.Message);
                IsExists = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsExists;
        }

        public static bool IsPersonExist(int PersonID)
        {

            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "SELECT Found= 1 FROM People WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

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
                Console.WriteLine("Error checking if person exists: " + ex.Message);
                IsExists = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsExists;
        }
    }
}