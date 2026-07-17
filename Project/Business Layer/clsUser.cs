using Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
namespace Business_Layer
{
    public class clsUser
    {
        enum _Mode { Update=0, Add=1}
        private _Mode Mode;
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }

        public bool IsActive { get; set; }
        public clsUser()
        {
            UserID = -1;
            PersonID = -1;
            UserName = "";
            Password = "";
            Name = "";
            IsActive = false;
            Mode = _Mode.Add;
        }

        private void  _GetFullName()
        {
            clsPerson person = clsPerson.FindPersonByID(PersonID);
          Name= person.GetFullName();
        }
        private clsUser(int id, int personID,string userName, string password, bool Active)
        {
            UserID = id;
            PersonID = personID;
            UserName = userName;
            Password = password;
            IsActive = Active;
            _GetFullName();
            Mode = _Mode.Update;

        }
       private bool _AddNewUser()
        {
            UserID = Data_Layer.clsUserData.AddNewUser(PersonID, UserName, Password, IsActive);
            return (UserID != -1);
        }
       public bool UpdateUser()
        {
            return Data_Layer.clsUserData.UpdateUser(UserID,PersonID,UserName,Password,IsActive);
        }
        public static clsUser FindUser(string Username, string Password)
        {
            int ID = -1;
            int personID = -1;
           
            bool IsActive = false;
            if (Data_Layer.clsUserData.GetUserbyIDandPassword(ref ID, Password, Username, ref IsActive, ref personID))
            {
                return new clsUser(ID, personID,Username, Password, IsActive);
            }
            return null;

        }
        public static clsUser FindUser(int userID)
        {
            int personID = -1;
            string username = "";
            string password = "";
            bool isActive = false;

            if (Data_Layer.clsUserData.FindUserByID(userID, ref username, ref password, ref isActive, ref personID))
            {
                return new clsUser(userID, personID, username, password, isActive);
            }

            return null;
        }

        static public DataTable GetUsers()
        {

            return Data_Layer.clsUserData.GetUsers();

        }
        static public bool IsUserExist(int personID)
        {

            return Data_Layer.clsUserData.IsUserExist(personID);
        }
        public bool Save()
        {
            switch (Mode) {
                case _Mode.Add:
                    {
                        if (_AddNewUser())
                        {
                            Mode = _Mode.Update;
                            _GetFullName();
                            return true;
                        }
                        return false;
                    }
                case _Mode.Update:
                    {
                        if (UpdateUser())
                        {
                            _GetFullName();
                            return true;
                        }
                        return false;
                    }
            
            }

            return false;




        }
        public static bool DeleteUser(int userID)
        {
            return Data_Layer.clsUserData.DeleteUser(userID);
        }
    }
}