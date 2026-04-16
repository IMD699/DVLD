using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataLayer
{

        public class clsInternationalLicenseDataAccess
        {

            public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
            {
                int InternationalLicenseID = -1;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"INSERT INTO InternationalLicenses (ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID)
                             VALUES (@ApplicationID,@DriverID,@IssuedUsingLocalLicenseID,@IssueDate,@ExpirationDate,@IsActive,@CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        InternationalLicenseID = insertedID;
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


                return InternationalLicenseID;
            }




            public static bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Update InternationalLicenses set ApplicationID = @ApplicationID,DriverID = @DriverID,IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,IssueDate = @IssueDate,ExpirationDate = @ExpirationDate,IsActive = @IsActive,CreatedByUserID = @CreatedByUserID where InternationalLicenseID = @InternationalLicenseID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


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




            public static bool DeleteInternationalLicense(int InternationalLicenseID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Delete InternationalLicenses where InternationalLicenseID = @InternationalLicenseID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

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




            public static DataTable GetAllInternationalLicenses()
            {
                DataTable dt = new DataTable();
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"SELECT * FROM InternationalLicenses;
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




            public static bool IsInternationalLicenseExist(int DriverID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT Found=1 FROM InternationalLicenses WHERE DriverID = @DriverID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@DriverID", DriverID);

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




            public static bool GetInternationalLicenseInfoByID(int InternationalLicenseID, ref int ApplicationID, ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT * FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        ApplicationID = (int)reader["ApplicationID"];
                        DriverID = (int)reader["DriverID"];
                        IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                        IssueDate = (DateTime)reader["IssueDate"];
                        ExpirationDate = (DateTime)reader["ExpirationDate"];
                        IsActive = (bool)reader["IsActive"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];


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

        public static bool GetInternationalLicenseInfoByApplicationID(ref int InternationalLicenseID,  int ApplicationID, ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool isFound = false;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "SELECT * FROM InternationalLicenses WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    InternationalLicenseID = (int)reader["InternationalLicenseID"];
                    DriverID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];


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
