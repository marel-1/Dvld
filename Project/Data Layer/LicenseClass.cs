using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Layer
{
 public class LicenseClass
    {


      public static bool FindLicenseClassByClassID( int LicenseClassID,
    ref string ClassName,
    ref string ClassDescription,
    ref byte MinimumAllowedAge,
    ref byte DefaultValidityLenght,
    ref float PaidFees)
        {
           bool  isfound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"select * from LicenseClasses where LicenseClassID=@LicenseClassID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ClassName = reader["ClassName"].ToString();
                    ClassDescription = reader["ClassDescription"].ToString();
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLenght = (byte)reader["DefaultValidityLength"];
                   PaidFees = Convert.ToSingle(reader["ClassFees"]);
                   isfound = true;

                }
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

        public static bool FindLicenseClassbyClassName(ref int LicenseClassID,
  string ClassName,
  ref string ClassDescription,
  ref byte MinimumAllowedAge,
  ref byte DefaultValidityLenght,
  ref float PaidFees)
        {
            bool isfound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"select * from LicenseClasses where ClassName=@ClassName";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClassName", ClassName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLenght = (byte)reader["DefaultValidityLength"];
                    PaidFees = Convert.ToSingle(reader["ClassFees"]);

                }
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



        public static DataTable GetLicenseClasses()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"select * from  LicenseClasses ;";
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








    }
}
