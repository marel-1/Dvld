using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
   public class clsUserData
    {

        static public bool GetUserbyIDandPassword(ref int UserID, string Password, string UserName, ref bool IsActive
            , ref int PersonID)
        {

            bool isfound = false;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"Select * from Users where UserName=@UserName and Password=@Password ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);



            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    PersonID = (int)reader["PersonID"];
                    UserID = (int)reader["UserID"];
                    IsActive = (bool)reader["IsActive"];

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

        public static bool FindUserByID(int UserID, ref string UserName, ref string Password,
    ref bool IsActive, ref int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }

                reader.Close();
            }
            catch
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        static public DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT 
        Users.UserID AS [User ID],
        Users.PersonID AS [Person ID],
        People.FirstName + ' ' + People.SecondName + ' ' + People.LastName AS [Full Name],
        Users.UserName,
        Users.IsActive AS [Is Active]
    FROM Users
    INNER JOIN People 
        ON People.PersonID = Users.PersonID
    ORDER BY Users.UserID ASC;";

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
                // handle error if needed
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        static public bool IsUserExist(int PersonID)
        {

            bool isfound = false;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select found=1 from Users    WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.Add("@PersonID", PersonID);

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
        public  static int AddNewUser(int PersonID,string UserName,string PassWord,bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"INSERT INTO Users
(PersonID,UserName,Password, IsActive
)
VALUES 
(@PersonID ,@UserName, @Password,
 @IsActive
       
 )
SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", PassWord);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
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




            return UserID;

        }
        public static bool UpdateUser(int UserID, int PersonID, string UserName, string PassWord, bool IsActive)
        {
            int rf = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE Users  
                     SET PersonID = @PersonID,
                         UserName = @UserName,
                         Password = @Password,
                         IsActive = @IsActive
                     WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", PassWord);
            command.Parameters.AddWithValue("@IsActive", IsActive);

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
        public static bool DeleteUser(int ID)
        {
            int raf = 0;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"Delete from Users
                 where UserID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                raf = command.ExecuteNonQuery();
            }
            catch
            {
                
            }
            finally
            {
                connection.Close();
            }
            return (raf > 0);
        }

    }
}
