using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public class TestTypeData
    {








        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select TestTypeID as [ID],TestTypeTitle as[Title],TestTypeDescription as [Description]
,TestTypeFees as [Fees]from TestTypes; ";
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
            catch
            {
           
            }
            finally
            {
                connection.Close();

            }
            return dt;
        }
        public static bool UpdateTestType(
    int id,
    string title,
    string description,
    decimal fees)
        {
            int rf = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE TestTypes
                     SET TestTypeTitle = @Title,
                         TestTypeDescription = @Description,
                         TestTypeFees = @Fees
                     WHERE TestTypeID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", id);
            command.Parameters.AddWithValue("@Title", title);
            command.Parameters.AddWithValue("@Description", description);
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
        public static bool FindTestTypeByID(
    int ID,
    ref string Title,
    ref string Description,
    ref decimal Fees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT
                        TestTypeTitle,
                        TestTypeDescription,
                        TestTypeFees
                     FROM TestTypes
                     WHERE TestTypeID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    Title = reader["TestTypeTitle"].ToString();
                    Description = reader["TestTypeDescription"].ToString();
                    Fees = (decimal)reader["TestTypeFees"];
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
