using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Data_Layer
{
   public class clsTestAppointmentData
    {

        public static bool FindTestAppointment(int TestAppointmentID,
            ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime
            AppointmentDate, ref float PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref 
            int RetakeTestApplicationID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select * from TestAppointments where TestAppointmentID=@TestAppointmentID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;

                    TestTypeID =( int)reader["TestTypeID"];
                    LocalDrivingLicenseApplicationID =(int) reader["LocalDrivingLicenseApplicationID"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];
                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];




                }
                reader.Close();

                 }
            catch (Exception ex)
            {


                isfound = false;





            }
            finally
            {
                connection.Close();
            }
            return isfound;

        }
        public static bool UpdateTestAppointment(
    int TestAppointmentID,
    int TestTypeID,
    int LocalDrivingLicenseApplicationID,
    DateTime AppointmentDate,
    float PaidFees,
    int CreatedByUserID,
    bool IsLocked, int RetakeTestApplicationID)
        {
            int rf = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE TestAppointments
                     SET TestTypeID = @TestTypeID,
                         LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                         AppointmentDate = @AppointmentDate,
                         PaidFees = @PaidFees,
                         CreatedByUserID = @CreatedByUserID,
                         IsLocked = @IsLocked , RetakeTestApplicationID=@RetakeTestApplicationID
                     WHERE TestAppointmentID = @TestAppointmentID";
            



            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            if (RetakeTestApplicationID == -1)

                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);


            try
            {
                connection.Open();
                rf = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // will add soon
            }
            finally
            {
                connection.Close();
            }

            return (rf > 0);
        }


        public static int AddNewTestAppointment(
    int TestTypeID,
    int LocalDrivingLicenseApplicationID,
    DateTime AppointmentDate,
    float PaidFees,
    int CreatedByUserID,
    bool IsLocked, int RetakeTestApplicationID)
        {
            int TestAppointmentID = -1;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"INSERT INTO TestAppointments
                    (TestTypeID,
                     LocalDrivingLicenseApplicationID,
                     AppointmentDate,
                     PaidFees,
                     CreatedByUserID,
                     IsLocked,RetakeTestApplicationID)
                     VALUES
                    (@TestTypeID,
                     @LocalDrivingLicenseApplicationID,
                     @AppointmentDate,
                     @PaidFees,
                     @CreatedByUserID,
                     @IsLocked,@RetakeTestApplicationID)

                     SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            if (RetakeTestApplicationID == -1)

                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null &&
                    int.TryParse(result.ToString(), out int insertedID))
                {
                    TestAppointmentID = insertedID;
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return TestAppointmentID;
        }

        static public DataTable GetTestAppointmentsByApplicationAndTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select TestAppointmentID as[Appointment ID] , AppointmentDate as[Appointment Date]
                      ,PaidFees as [Paid Fees] , IsLocked as [Is Locked ] from TestAppointments
                    where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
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
                // 
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        static public DataTable GetTestAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select TestAppointmentID as[Appointment ID] , AppointmentDate as[Appointment Date]
                      ,PaidFees as [Paid Fees] , IsLocked as [Is Locked ] from TestAppointments;
                  ";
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
               
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = -1;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"select TestID from Tests where TestAppointmentID=@TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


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






    }




}

    

