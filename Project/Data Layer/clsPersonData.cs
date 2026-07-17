using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public class clsPersonData
    {
        static public DataTable GetPeople()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT 
     PersonID as [Person ID],
      NationalNo as [National No] ,
    FirstName AS [First Name],
    SecondName AS [Second Name],
    ThirdName AS [Third Name],
    LastName AS [Last Name],
    CASE 
        WHEN Gendor = 0 THEN 'Male'
        WHEN Gendor = 1 THEN 'Female'
    END AS Gendor,
    DateOfBirth AS [Date Of Birth],
    Countries.CountryName AS [Nationality],
   Phone,
    Email 
        FROM People
            INNER JOIN Countries 
    ON People.NationalityCountryID = Countries.CountryID
order by PersonID ASC; ";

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
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
   


  public  static int AddNewPerson( string Nationalno, string FirstName, string SecondName,
        string ThirdName, string LastName, 
        string Phone, string Email, short Gendor,DateTime DateOfBirth, string Image, string Address, int Nationality)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"INSERT INTO People 
(Nationalno, FirstName, SecondName, ThirdName, LastName, Phone, Email, Gendor,DateOfBirth, ImagePath, Address,
NationalityCountryID)
VALUES 
(@Nationalno, @FirstName, @SecondName, @ThirdName, @LastName, @Phone, @Email,
 @Gendor,
        @DateOfBirth ,@Image, @Address, 
 @Nationality)
SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Nationalno", Nationalno);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);

            // ThirdName (check)
            if (ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Phone", Phone);

            // Email (check)
            if (Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            // Gender
            command.Parameters.AddWithValue("@Gendor", Gendor);

            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);

            // ImagePath (check)
            if (Image != "")
                command.Parameters.AddWithValue("@Image", Image);
            else
                command.Parameters.AddWithValue("@Image", System.DBNull.Value);

            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Nationality", Nationality);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }




            return PersonID;

        }

        public static bool FindPersonByID( int ID, ref string Nationalno,
            ref string
            FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref string Phone, ref string Email, 
            ref short Gendor, ref string Image, 
            ref string Address, ref DateTime DateOfBirth, ref int Nationality)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"SELECT
   
      NationalNo,
    FirstName,
    SecondName,
    ThirdName,
    LastName,
    Gendor
   ,
    DateOfBirth,
    NationalityCountryID,ImagePath, Address,
        Phone,
    Email
        FROM People
                  Where PersonID = @ID;";
            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.Add("@ID",ID);
            
            try {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
            {
                isFound = true;

                
                Nationalno = reader["NationalNo"].ToString();
                FirstName = reader["FirstName"].ToString();
                SecondName = reader["SecondName"].ToString();

                ThirdName = reader["ThirdName"] == DBNull.Value ? "" : reader["ThirdName"].ToString();
                LastName = reader["LastName"].ToString();
                Phone = reader["Phone"].ToString();
                Email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString();

                Gendor = Convert.ToInt16(reader["Gendor"]);
                Image = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString();
                Address = reader["Address"] == DBNull.Value ? "" : reader["Address"].ToString();
                DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["DateOfBirth"];
                Nationality = (int)reader["NationalityCountryID"];
            }
            else
            {
                isFound = false;
            }

            reader.Close();
        }
    catch (Exception ex)
    {
       
        isFound = false;
    }
    finally
    {
        connection.Close();
    }

                return isFound;
        }

        public static bool FindPersonByNationalno(ref int ID,  string Nationalno,
            ref string
            FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref string Phone, ref string Email,
            ref short Gendor, ref string Image,
            ref string Address, ref DateTime DateOfBirth, ref int Nationality)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"SELECT
   
      PersonID,
    FirstName,
    SecondName,
    ThirdName,
    LastName,
    Gendor
   ,
    DateOfBirth,
    NationalityCountryID,ImagePath, Address,
        Phone,
    Email
        FROM People
                  Where  Nationalno= @Nationalno;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Nationalno", Nationalno);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;


                    ID= (int)reader["PersonID"];
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();

                    ThirdName = reader["ThirdName"] == DBNull.Value ? "" : reader["ThirdName"].ToString();
                    LastName = reader["LastName"].ToString();
                    Phone = reader["Phone"].ToString();
                    Email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString();

                    Gendor = Convert.ToInt16(reader["Gendor"]);
                    Image = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString();
                    Address = reader["Address"] == DBNull.Value ? "" : reader["Address"].ToString();
                    DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["DateOfBirth"];
                    Nationality = (int)reader["NationalityCountryID"];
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


        public static bool Delete(int ID)
        {
            int raf = 0;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
           
            string query = @"Delete from People
                 where PersonID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                raf = command.ExecuteNonQuery();
            }
            catch
            {
                // i will add soon
            }
            finally
            {
                connection.Close();
            }
            return (raf > 0);
        }
        public static bool UpdatePerson(
        int id,
     string nationalno,
           string firstName,
          string secondName,
         string thirdName,
        string lastName,
        string phone,
        string email,
         short gendor,
      DateTime dateOfBirth,
      string image,
      string address,
      int nationality)
        {
            int rf = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE People  
                     SET Nationalno = @Nationalno,
                         FirstName = @FirstName,
                         SecondName = @SecondName,
                         ThirdName = @ThirdName,
                         LastName = @LastName,
                         Phone = @Phone,
                         Email = @Email,
                         Gendor = @Gendor
                                     ,
                         DateOfBirth = @DateOfBirth,
                         ImagePath = @Image,
                         Address = @Address,
                         NationalityCountryID = @Nationality
                     WHERE PersonID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", id);
            command.Parameters.AddWithValue("@Nationalno", nationalno);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@SecondName", secondName);

            // ThirdName
            if (thirdName != "")
                command.Parameters.AddWithValue("@ThirdName", thirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Phone", phone);

            // Email
            if (email != "")
                command.Parameters.AddWithValue("@Email", email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            command.Parameters.AddWithValue("@Gendor", gendor);
            command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);

            // Image
            if (image != "")
                command.Parameters.AddWithValue("@Image", image);
            else
                command.Parameters.AddWithValue("@Image", System.DBNull.Value);

            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@Nationality", nationality);

            try
            {
                connection.Open();
                rf = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
              //will add soon
            }
            finally
            {
                connection.Close();
            }

            return (rf > 0);
        }
        


       static  public bool IsPersonExist(int ID)
        {

            bool isfound=false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select found=1 from People    WHERE PersonID = @ID";
            SqlCommand command=new SqlCommand(query, connection);


            command.Parameters.Add("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();







                isfound = reader.HasRows;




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

        static public bool IsPersonExist(string Nationalno)
        {

            bool isfound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select found=1 from People  Where  Nationalno= @Nationalno;";
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.Add("@Nationalno", Nationalno);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();







                isfound = reader.HasRows;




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




    }


}


    



    



  




    

