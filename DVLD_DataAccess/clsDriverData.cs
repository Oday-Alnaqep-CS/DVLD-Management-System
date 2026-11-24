using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsDriverData
    {
        public static bool GetDriverInfoByDriverID(int DriverID, ref int PersonID,
            ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            string Query = "SELECT DriverID, PersonID, CreatedByUserID, CreatedDate " +
                           "FROM Drivers WHERE DriverID = @DriverID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;
                try
                {
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (!Reader.Read())
                            return false;

                        PersonID = Convert.ToInt32(Reader["PersonID"]);
                        CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                        CreatedDate = Convert.ToDateTime(Reader["CreatedDate"]);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDriverInfoByDriverID: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool GetDriverInfoByPersonID(int PersonID, ref int DriverID,
            ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            string Query = "SELECT DriverID, PersonID, CreatedByUserID, CreatedDate " +
                           "FROM Drivers WHERE PersonID = @PersonID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                try
                {
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (!Reader.Read())
                            return false;

                        DriverID = Convert.ToInt32(Reader["DriverID"]);
                        CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                        CreatedDate = Convert.ToDateTime(Reader["CreatedDate"]);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetDriverInfoByPersonID: " + ex.Message);
                    return false;
                }
            }
        }

        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            string Query  =
                           "SELECT Drivers.DriverID, Drivers.PersonID, People.NationalID, " +
                           "LTRIM(RTRIM(REPLACE( " +
                               "ISNULL(People.FirstName, '') + ' ' + " +
                               "ISNULL(People.SecondName, '') + ' ' + " +
                               "ISNULL(People.ThirdName, '') + ' ' + " +
                               "ISNULL(People.LastName, ''), " +
                               "'  ', ' ' " +
                           "))) AS FullName, " +
                           "Drivers.CreatedDate, " +
                           "(SELECT COUNT(*) FROM Licenses WHERE Licenses.DriverID = Drivers.DriverID AND Licenses.IsActive = 1) AS ActiveLicense " +
                           "FROM Drivers " +
                           "INNER JOIN People ON Drivers.PersonID = People.PersonID;";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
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
                catch(Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting all Drivers: " + ex.Message);
                }
            }
            return dt;
        }

        public static int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;
            string Query = "INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate) " +
                           "VALUES (@PersonID, @CreatedByUserID, @CreatedDate); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query,Connection))
            {
                Command.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                Command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;
                Command.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = DateTime.Now;
                try
                {
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && Result != DBNull.Value)
                    {
                        DriverID = Convert.ToInt32(Result);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error adding Driver: " + ex.Message);
                }
            }
            return DriverID;
        }

        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID,
            DateTime CreatedDate)
        {
            const string Query = "UPDATE Drivers SET PersonID = @PersonID, " +
                                 "CreatedByUserID = @CreatedByUserID, CreatedDate = @CreatedDate " +
                                 "WHERE DriverID = @DriverID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;
                Command.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                Command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = CreatedByUserID;
                Command.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = CreatedDate;

                try
                {
                    Connection.Open();
                    return Command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error updating Driver: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool DeleteDriver(int DriverID)
        {
            const string Query = "DELETE FROM Drivers WHERE DriverID = @DriverID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;

                try
                {
                    Connection.Open();
                    return Command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error deleting Driver: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool IsDriverExist(int DriverID)
        {
            const string Query = "SELECT COUNT(1) FROM Drivers WHERE DriverID = @DriverID";

            using (SqlConnection Connection = new SqlConnection(clsDataConnection.ConnectionString))
            using (SqlCommand Command = new SqlCommand(Query, Connection))
            {
                Command.Parameters.Add("@DriverID", SqlDbType.Int).Value = DriverID;

                try
                {
                    Connection.Open();
                    return Convert.ToInt32(Command.ExecuteScalar()) > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error checking Driver: " + ex.Message);
                    return false;
                }
            }
        }


    }
}
