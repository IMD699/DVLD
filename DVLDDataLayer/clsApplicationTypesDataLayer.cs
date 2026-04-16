using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace DVLDDataLayer
{





    public class clsApplicationTypeDataAccess
    {

        public static int AddNewApplicationType(string ApplicationTypeTitle, int ApplicationFees)
        {
            int ApplicationTypeID = -1;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"INSERT INTO ApplicationTypes (ApplicationTypeTitle,ApplicationFees)
                             VALUES (@ApplicationTypeTitle,@ApplicationFees);
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ApplicationTypeID = insertedID;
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


            return ApplicationTypeID;
        }




        public static bool UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, int ApplicationFees)
        {
            int rowsAffected = 0;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"Update ApplicationTypes set ApplicationTypeTitle = @ApplicationTypeTitle,ApplicationFees = @ApplicationFees where ApplicationTypeID = @ApplicationTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);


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




        public static bool DeleteApplicationType(int ApplicationTypeID)
        {
            int rowsAffected = 0;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"Delete ApplicationTypes where ApplicationTypeID = @ApplicationTypeID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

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




        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"SELECT * FROM ApplicationTypes;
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




        public static bool IsApplicationTypeExist(int ApplicationTypeID)
        {
            bool isFound = false;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "SELECT Found=1 FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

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




        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref int ApplicationFees)
        {
            bool isFound = false;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "SELECT * FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = Convert.ToInt32(reader["ApplicationFees"]);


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

        public static int GetLicenseFees(int ApplicationTypeID)
        {
            int ApplicationTypeFees = -1;
            string ConnectionString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"select ApplicationTypes.ApplicationFees from ApplicationTypes where ApplicationTypeID = @ApplicationTypeID;
                             ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && result != DBNull.Value)
                {
                    ApplicationTypeFees = Convert.ToInt32(result);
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


            return ApplicationTypeFees;

        }

    }
}
