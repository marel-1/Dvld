using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
  public class clsLicenseData
    {


        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"SELECT        Licenses.LicenseID
                            FROM Licenses INNER JOIN
                                                     Drivers ON Licenses.DriverID = Drivers.DriverID
                            WHERE  
                             
                             Licenses.LicenseClass = @LicenseClass 
                              AND Drivers.PersonID = @PersonID
                              And IsActive=1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }

            catch (Exception ex)
            {
             

            }

            finally
            {
                connection.Close();
            }


            return LicenseID;
        }

        public static bool DeactivateLicense(int LicenseID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE Licenses
                           SET 
                              IsActive = 0
                             
                         WHERE LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool FindLicense(int LicenseID,
            ref int DriverID, ref int ApplicationID, ref int
            LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref
            bool IsActive, ref float PaidFees, ref int CreatedByUserID,ref byte IssueReason)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);
            string query = @"select * from Licenses where LicenseID=@LicenseID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;

                    DriverID = (int)reader["DriverID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate= (DateTime)reader["ExpirationDate"]; 
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsActive = (bool)reader["IsActive"];
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    IssueReason= (byte)reader["IssueReason"];
                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";
                    else
                        Notes = reader["Notes"].ToString();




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
        public static bool UpdateLicense(
    int LicenseID,
    int DriverID,
    int ApplicationID,
    int LicenseClass,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string Notes,
    bool IsActive,
    float PaidFees,
    int CreatedByUserID,
 byte IssueReason)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"UPDATE Licenses
                     SET DriverID = @DriverID,
                         ApplicationID = @ApplicationID,
                         LicenseClass = @LicenseClass,
                         IssueDate = @IssueDate,
                         ExpirationDate = @ExpirationDate,
                         Notes = @Notes,
                         IsActive = @IsActive,
                         PaidFees = @PaidFees,
                         CreatedByUserID = @CreatedByUserID,
                         IssueReason = @IssueReason
                     WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);

            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
              
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static int AddNewLicense(
    int DriverID,
    int ApplicationID,
    int LicenseClass,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string Notes,
    bool IsActive,
    float PaidFees,
    int CreatedByUserID,
   byte IssueReason)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"INSERT INTO Licenses
                    (
                        DriverID,
                        ApplicationID,
                        LicenseClass,
                        IssueDate,
                        ExpirationDate,
                        Notes,
                        IsActive,
                        PaidFees,
                        CreatedByUserID,
                        IssueReason
                    )
                    VALUES
                    (
                        @DriverID,
                        @ApplicationID,
                        @LicenseClass,
                        @IssueDate,
                        @ExpirationDate,
                        @Notes,
                        @IsActive,
                        @PaidFees,
                        @CreatedByUserID,
                        @IssueReason
                    );

                    SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);

            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    LicenseID = ID;
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }


        public static DataTable GetALlLicensesByDriverID(int DriverID)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ContactsDataAccessLayer.connectionstring);

            string query = @"select LicenseID as [Lic.ID],ApplicationID as[App.ID],
LicenseClasses.ClassName as [Class Name ] , 
IssueDate as [ Issue Date],ExpirationDate as [Expiration Date],IsActive as [Is Active] from Licenses 
inner join LicenseClasses on LicenseClasses.LicenseClassID=Licenses.LicenseClass 
where DriverID=@DriverID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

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
