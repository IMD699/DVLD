using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.People
{




        public class clsCountryDataAccess
        {

            public static int AddNewCountry(string CountryName)
            {
                int CountryID = -1;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"INSERT INTO Countries (CountryName)
                             VALUES (@CountryName);
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CountryName", CountryName);


                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        CountryID = insertedID;
                    }
                }

                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);

                }

                finally
                {
                    connection.Close();
                }


                return CountryID;
            }




            public static bool UpdateCountry(int CountryID, string CountryName)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Update Countries set CountryName = @CountryName where CountryID = @CountryID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CountryID", CountryID);
                command.Parameters.AddWithValue("@CountryName", CountryName);


                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();



                }

                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    return false;
                }

                finally
                {
                    connection.Close();
                }


                return (rowsAffected > 0); ;
            }




            public static bool DeleteCountry(int CountryID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Delete Countries where CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    connection.Open();

                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);

                }

                finally
                {
                    connection.Close();
                }


                return (rowsAffected > 0);
            }




            public static DataTable GetAllCountries()
            {
                DataTable dt = new DataTable();
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"SELECT * FROM Countries;
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);


                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)

                    {
                        dt.Load(reader);
                    }

                    reader.Close();

                }

                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);

                }

                finally
                {
                    connection.Close();
                }


                return dt;
            }




            public static bool IsCountryExist(int CountryID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT Found=1 FROM Countries WHERE CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    isFound = reader.HasRows;

                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    isFound = false;

                }

                finally
                {
                    connection.Close();
                }


                return isFound;
            }




            public static bool GetCountryInfoByID(int CountryID, ref string CountryName)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT * FROM Countries WHERE CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        CountryName = (string)reader["CountryName"];


                    }
                    else
                    {
                        isFound = false;
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    isFound = false;

                }

                finally
                {
                    connection.Close();
                }


                return isFound;
            }



        }
}
