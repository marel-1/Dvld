using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public class ApplicationTypeData
    {


       public static DataTable GetAllApplicationTypes()
        {


            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select ApplicationTypeID as [ID],ApplicationTypeTitle as [Title] ,ApplicationFees 
                as [Fees]from ApplicationTypes";
            SqlCommand command= new SqlCommand(query, connection);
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
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;









        }
        public static bool UpdateApplicationType(
    int id,
    string title,
    decimal fees)
        {
            int rf = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE ApplicationTypes
                     SET ApplicationTypeTitle = @Title,
                         ApplicationFees = @Fees
                     WHERE ApplicationTypeID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", id);
            command.Parameters.AddWithValue("@Title", title);
            command.Parameters.AddWithValue("@Fees", fees);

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
        public static bool FindApplicationTypeByID(
    int ID,
    ref string Title,
    ref decimal Fees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT
                        ApplicationTypeTitle,
                        ApplicationFees
                     FROM ApplicationTypes
                     WHERE ApplicationTypeID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    Title = reader["ApplicationTypeTitle"].ToString();
                    Fees = (decimal)reader["ApplicationFees"];
                }
                else
                {
                    isFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // Optional: log ex.Message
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