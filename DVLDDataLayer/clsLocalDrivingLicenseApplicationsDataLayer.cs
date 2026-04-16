using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
namespace DVLDDataLayer
{
    public class clsLocalDrivingLicenseApplicationDataAccess
    {

        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID,LicenseClassID)
                             VALUES (@ApplicationID,@LicenseClassID);
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LocalDrivingLicenseApplicationID = insertedID;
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


            return LocalDrivingLicenseApplicationID;
        }


        public static string GetLicenseClassTitle(int LicenseClassID)
        {
            string LicenseTitle = " ";
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"Select ClassName from LicenseClasses where LicenseClassID = @LicenseClassID;
                             ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    LicenseTitle = result.ToString();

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


            return LicenseTitle;

        }
    
            public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Update LocalDrivingLicenseApplications set ApplicationID = @ApplicationID,LicenseClassID = @LicenseClassID where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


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




            public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Delete LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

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




            public static DataTable GetAllLocalDrivingLicenseApplications()
            {
                DataTable dt = new DataTable();
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"SELECT * FROM LocalDrivingLicenseApplications;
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




            public static bool IsLocalDrivingLicenseApplicationExist(int LocalDrivingLicenseApplicationID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT Found=1 FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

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




            public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        ApplicationID = (int)reader["ApplicationID"];
                        LicenseClassID = (int)reader["LicenseClassID"];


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
