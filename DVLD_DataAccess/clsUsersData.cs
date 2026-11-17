using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsUsersData
    {
        public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT * FROM Users WHERE UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)Reader["PersonID"];
                    UserName = (string)Reader["UserName"];
                    Password = (string)Reader["Password"];
                    IsActive = (bool)Reader["IsActive"]; 
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving User by ID: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetUserInfoByPersonID(  int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT * FROM Users WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    UserID = (int)Reader["UserID"];
                    UserName = (string)Reader["UserName"];
                    Password = (string)Reader["Password"];
                    IsActive = (bool)Reader["IsActive"];
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving User by Username: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetUserInfoByUsername(string UserName, ref int UserID, ref int PersonID, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT * FROM Users WHERE UserName = @UserName";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    UserID = (int)Reader["UserID"];
                    PersonID = (int)Reader["PersonID"];
                    Password = (string)Reader["Password"];
                    IsActive = (bool)Reader["IsActive"];
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving User by Username: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetUserInfoByUsernameAndPassword(string UserName, string Password, ref int UserID, ref int PersonID, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT * FROM Users WHERE TRIM(UserName) = TRIM(@UserName) AND TRIM(Password) = TRIM(@Password)";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;
                    UserID = (int)Reader["UserID"];
                    PersonID = (int)Reader["PersonID"];
                    IsActive = (bool)Reader["IsActive"];
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving User by Username: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int NewUserID = -1;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "INSERT INTO Users (PersonID, UserName, Password, IsActive) " +
                           "VALUES (@PersonID, @UserName, @Password, @IsActive); " +
                           "SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                {
                    NewUserID = id;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding new user: " + ex.Message);
                NewUserID = -1;
            }
            finally
            {
                Connection.Close();
            }
            return NewUserID;
        }

        public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            bool IsUpdated = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "UPDATE Users SET PersonID = @PersonID, UserName = @UserName, Password = @Password, IsActive = @IsActive " +
                           "WHERE UserID = @UserID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserID", UserID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();
                IsUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating user: " + ex.Message);
                IsUpdated = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsUpdated;
        }

        public static bool DeleteUser(int UserID)
        {
            bool IsDeleted = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "DELETE FROM Users WHERE UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();
                IsDeleted = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting user: " + ex.Message);
                IsDeleted = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsDeleted;
        }

        public static DataTable GetAllUsers()
        {
            DataTable UsersTable = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT Users.UserID AS [User ID], Users.PersonID AS [Person ID], " +
                 "People.FirstName + ' ' + People.SecondName + ' ' +ISNULL(' ' + People.ThirdName, '') + ' ' + People.LastName AS [Full Name], " +
                 "Users.UserName, Users.IsActive " +
                 "FROM Users LEFT JOIN People ON Users.PersonID = People.PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();
                SqlDataAdapter Adapter = new SqlDataAdapter(Command);
                Adapter.Fill(UsersTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving all users: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return UsersTable;
        }

        public static bool IsUserExist(int UserID)
        {
            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Users WHERE UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null)
                {
                    IsExists = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking if user exists: " + ex.Message);
                IsExists = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsExists;
        }

        public static bool IsUserExist(string UserName)
        {
            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Users WHERE UserName = @UserName";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null)
                {
                    IsExists = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking if user exists: " + ex.Message);
                IsExists = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsExists;
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Users WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null)
                {
                    IsExists = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking if user exists for person ID: " + ex.Message);
                IsExists = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsExists;
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            bool IsChanged = false;
            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);

            string Query = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);
            Command.Parameters.AddWithValue("@NewPassword", NewPassword);


            try
            {
                Connection.Open();
                int rowsAffected = Command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    IsChanged = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error changing password: " + ex.Message);
                IsChanged = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsChanged;
        }

        public static bool IsUserActive(string UserName)
        {
            bool IsActive = false;

            SqlConnection Connection = new SqlConnection(clsDataConnectionSettings.ConnectionString);
            string Query = "SELECT IsActive FROM Users WHERE UserName = @UserName";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && Result != DBNull.Value)
                {
                    IsActive = Convert.ToBoolean(Result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking if user is active: " + ex.Message);
                IsActive = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsActive;
        }
    }
}