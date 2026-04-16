using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;
namespace DVLDDataLayer
{

        public class clsDetainedLicenseDataAccess
        {

            public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate, int FineFees, int CreatedByUserID, bool IsReleased, 
                DateTime? ReleaseDate, int? ReleasedByUserID, int? ReleaseApplicationID)
            {
                int DetainID = -1;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"INSERT INTO DetainedLicenses (LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased,ReleaseDate,ReleasedByUserID,ReleaseApplicationID)
                             VALUES (@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,@IsReleased,@ReleaseDate,@ReleasedByUserID,@ReleaseApplicationID);
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);
                command.Parameters.AddWithValue("@DetainDate", DetainDate);
                command.Parameters.AddWithValue("@FineFees", FineFees);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                command.Parameters.AddWithValue("@IsReleased", IsReleased);
                if (ReleaseDate != null)
                    command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                else
                    command.Parameters.AddWithValue("@ReleaseDate", System.DBNull.Value);
                if (ReleasedByUserID != null)
                    command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                else
                    command.Parameters.AddWithValue("@ReleasedByUserID", System.DBNull.Value);
                if (ReleaseApplicationID != null)
                    command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                else
                    command.Parameters.AddWithValue("@ReleaseApplicationID", System.DBNull.Value);


                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        DetainID = insertedID;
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


                return DetainID;
            }




            public static bool UpdateDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate, int FineFees, int CreatedByUserID, 
                bool IsReleased, DateTime? ReleaseDate, int? ReleasedByUserID, int? ReleaseApplicationID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Update DetainedLicenses set LicenseID = @LicenseID,DetainDate = @DetainDate,FineFees = @FineFees,CreatedByUserID = @CreatedByUserID,IsReleased = @IsReleased,ReleaseDate = @ReleaseDate,ReleasedByUserID = @ReleasedByUserID,ReleaseApplicationID = @ReleaseApplicationID where DetainID = @DetainID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DetainID", DetainID);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);
                command.Parameters.AddWithValue("@DetainDate", DetainDate);
                command.Parameters.AddWithValue("@FineFees", FineFees);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                command.Parameters.AddWithValue("@IsReleased", IsReleased);
                if (ReleaseDate != null)
                    command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                else
                    command.Parameters.AddWithValue("@ReleaseDate", System.DBNull.Value);
                if (ReleasedByUserID != null)
                    command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                else
                    command.Parameters.AddWithValue("@ReleasedByUserID", System.DBNull.Value);
                if (ReleaseApplicationID != null)
                    command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                else
                    command.Parameters.AddWithValue("@ReleaseApplicationID", System.DBNull.Value);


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




            public static bool DeleteDetainedLicense(int DetainID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Delete DetainedLicenses where DetainID = @DetainID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@DetainID", DetainID);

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




            public static DataTable GetAllDetainedLicenses()
            {
                DataTable dt = new DataTable();
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"select DetainedLicenses.DetainID , DetainedLicenses.LicenseID ,  DetainedLicenses.DetainDate , DetainedLicenses.IsReleased
 , DetainedLicenses.FineFees , DetainedLicenses.ReleaseDate , People.NationalNo , People.FirstName + ' ' + People.SecondName +' ' + People.LastName + ' ' as [FullName] , DetainedLicenses.ReleaseApplicationID
 from DetainedLicenses join Licenses on Licenses.LicenseID = DetainedLicenses.LicenseID
 join Drivers on Drivers.DriverID = Licenses.DriverID
 join People on Drivers.PersonID = People.PersonID;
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




            public static bool IsDetainedLicenseExist(int LicenseID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT Found=1 FROM DetainedLicenses WHERE LicenseID = @LicenseID and IsReleased = 0 ";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@LicenseID", LicenseID);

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




            public static bool GetDetainedLicenseInfoByID(int DetainID, ref int LicenseID, ref DateTime DetainDate, ref int FineFees, ref int CreatedByUserID, ref bool IsReleased, 
                ref DateTime? ReleaseDate, ref int? ReleasedByUserID, ref int? ReleaseApplicationID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT * FROM DetainedLicenses WHERE DetainID = @DetainID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@DetainID", DetainID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        LicenseID = (int)reader["LicenseID"];
                        DetainDate = (DateTime)reader["DetainDate"];
                        FineFees = (int)reader["FineFees"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsReleased = (bool)reader["IsReleased"];
                        if (reader["ReleaseDate"] != DBNull.Value) { ReleaseDate = (DateTime)reader["ReleaseDate"]; } else { ReleaseDate = DateTime.Today; }
                        if (reader["ReleasedByUserID"] != DBNull.Value) { ReleasedByUserID = (int)reader["ReleasedByUserID"]; } else { ReleasedByUserID = -1; }
                        if (reader["ReleaseApplicationID"] != DBNull.Value) { ReleaseApplicationID = (int)reader["ReleaseApplicationID"]; } else { ReleaseApplicationID = -1; }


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

        public static bool GetDetainedLicenseInfoByLicenseID(ref int DetainID,  int LicenseID, ref DateTime DetainDate, ref int FineFees, ref int CreatedByUserID, ref bool IsReleased,
                ref DateTime? ReleaseDate, ref int? ReleasedByUserID, ref int? ReleaseApplicationID)
        {
            bool isFound = false;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID and IsReleased = 0";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = Convert.ToInt32(reader["FineFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];
                    if (reader["ReleaseDate"] != DBNull.Value) { ReleaseDate = (DateTime)reader["ReleaseDate"]; } else { ReleaseDate = DateTime.Today; }
                    if (reader["ReleasedByUserID"] != DBNull.Value) { ReleasedByUserID = (int)reader["ReleasedByUserID"]; } else { ReleasedByUserID = -1; }
                    if (reader["ReleaseApplicationID"] != DBNull.Value) { ReleaseApplicationID = (int)reader["ReleaseApplicationID"]; } else { ReleaseApplicationID = -1; }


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
