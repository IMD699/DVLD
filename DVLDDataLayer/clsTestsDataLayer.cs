using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace DVLDDataLayer
{

        public class clsTestDataAccess
        {

            public static int AddNewTest(int TestAppointmentID, string Notes, bool TestResult, int CreatedByUserID)
            {
                int TestID = -1;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"INSERT INTO Tests (TestAppointmentID,Notes,TestResult,CreatedByUserID)
                             VALUES (@TestAppointmentID,@Notes,@TestResult,@CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                if (Notes != null)
                    command.Parameters.AddWithValue("@Notes", Notes);
                else
                    command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                command.Parameters.AddWithValue("@TestResult", TestResult);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        TestID = insertedID;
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


                return TestID;
            }




            public static bool UpdateTest(int TestID, int TestAppointmentID, string Notes, bool TestResult, int CreatedByUserID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Update Tests set TestAppointmentID = @TestAppointmentID,Notes = @Notes,TestResult = @TestResult,CreatedByUserID = @CreatedByUserID where TestID = @TestID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TestID", TestID);
                command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                if (Notes != null)
                    command.Parameters.AddWithValue("@Notes", Notes);
                else
                    command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                command.Parameters.AddWithValue("@TestResult", TestResult);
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




            public static bool DeleteTest(int TestID)
            {
                int rowsAffected = 0;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"Delete Tests where TestID = @TestID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@TestID", TestID);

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




            public static DataTable GetAllTests()
            {
                DataTable dt = new DataTable();
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = @"SELECT * FROM Tests;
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




            public static bool IsTestExist(int TestID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT Found=1 FROM Tests WHERE TestID = @TestID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@TestID", TestID);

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


        public static bool IsTestExist(int LocalDrivingLicenseApplicationID , int TestTypeID , int LicenseClassID)
        {
            bool isFound = false;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"SELECT found = 1 FROM Tests join TestAppointments on Tests.TestAppointmentID = TestAppointments.TestAppointmentID
join LocalDrivingLicenseApplications on
LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
= @LocalDrivingLicenseApplicationID and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID and Tests.TestResult =1 and TestTypeID = @TestTypeID;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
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

        public static bool GetTestInfoByID(int TestID, ref int TestAppointmentID, ref string Notes, ref bool TestResult, ref int CreatedByUserID)
            {
                bool isFound = false;
                string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

                SqlConnection connection = new SqlConnection(ConnectionString);

                string query = "SELECT * FROM Tests WHERE TestID = @TestID";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@TestID", TestID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        TestAppointmentID = (int)reader["TestAppointmentID"];
                        if (reader["Notes"] != DBNull.Value) { Notes = (string)reader["Notes"]; } else { Notes = ""; }
                        TestResult = (bool)reader["TestResult"];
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

        public static int TestsTrials(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
            int PassedTests = -1;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"select count(*) from TestAppointments join LocalDrivingLicenseApplications on 
LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
join Tests on tests.TestAppointmentID = TestAppointments.TestAppointmentID
join Applications on LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and TestResult = 0 and TestTypeID = @TestTypeID 
and (Applications.ApplicationTypeID = 1 Or Applications.ApplicationTypeID = 7)
;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PassedTests = insertedID;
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


            return PassedTests;
        }

    }
    }
