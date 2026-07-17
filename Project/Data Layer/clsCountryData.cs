using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public class clsCountryData
    {
        public static bool GetCountryInfoByID(int id, ref string CountryName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"Select * from Countries where CountryID=@CountryID; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", id);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    CountryName = reader["CountryName"].ToString();
                    isfound = true;
                }

                reader.Close();

            }catch
            { isfound = false; }
            finally{
                connection.Close();
            }


            return isfound;








        }
        public static bool GetCountryInfoByCountryName( ref int id,  string CountryName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"Select * from Countries where CountryName=@CountryName; ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    id = (int)reader["CountryID"];
                    isfound = true;
                }

                reader.Close();

            }
            catch
            { isfound = false; }
            finally
            {
                connection.Close();
            }


            return isfound;








        }
       public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"Select * from Countries order by CountryName; ";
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
            catch
            {
                // will add soon
            }
            finally
            {
                connection.Close();
               
            }
            return dt;
        }
    }

    }

