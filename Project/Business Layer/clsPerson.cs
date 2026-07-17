using Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
namespace Business_Layer
{
    public class clsPerson
    {
       private enum _Mode {Add=0,Update }
      private  _Mode Mode;
        public int ID {set; get;
        }
        public string Nationalno { get; set; }
        public string FirstName {  get; set; }
        public string SecondName {  get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email {  get; set; }
        public short Gendor { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }
        public int Nationality { get; set; }
        public DateTime DateOfBirth { get; set; }
        public clsCountry Country { get; set; }
        public clsPerson()
        {
            ID = -1;
            Mode = _Mode.Add;
            Nationalno = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            Phone = "";
            Email = "";
            DateOfBirth= DateTime.Now;
            Gendor = -1;

            Image = "";

            Address = "";

            Nationality = -1;
            
        }
       public string GetFullName()
        {
            return (FirstName + " " + SecondName + " " + LastName);
        }
        private clsPerson(int id, string nationalno, string firstName,
            string secondName,
            string thirdName, string lastName, string phone, 
            string email, short gendor, string image, string address, int nationality, DateTime dateOfBirth)
        {
            this.ID = id;
            this.Nationalno = nationalno;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.Phone = phone;
            this.Email = email;
            this.Gendor = gendor;
            this.Image = image;
            this.Address = address;
            this.Nationality = nationality;

            this.DateOfBirth = dateOfBirth;
            SetCountryData();
            Mode = _Mode.Update;
        }
        private bool _AddNewPerson()
        {
            ID = Data_Layer.clsPersonData.AddNewPerson(this.Nationalno, this.FirstName,SecondName,
                ThirdName,
                LastName, Phone, Email, Gendor
                , DateOfBirth, Image, Address, Nationality);
            return (ID != -1);
        }
        static public DataTable GetPeople()
        {
            return Data_Layer.clsPersonData.GetPeople();
        }
       public static  clsPerson FindPersonByID(int id)
        {
            string nationalno = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string phone = "";
            string email = "";
           short gendor = 3;
            string image = "";
            string address = "";
           int nationality = -1;
            DateTime dateOfBirth = DateTime.Now;
            if (Data_Layer.clsPersonData.FindPersonByID( id, ref nationalno, ref firstName,
                ref secondName, ref thirdName, ref lastName, ref phone, ref email, 
                ref gendor, ref image, ref address, ref dateOfBirth, ref nationality))
            {
                return new clsPerson(id, nationalno, firstName, secondName,
                    thirdName,
                    lastName, phone, email, gendor,
                    image, address, nationality, dateOfBirth);
            }
            return null;

        }
        public static clsPerson FindPersonByNationalNo(string nationalno)
        {
            int id = -1;
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string phone = "";
            string email = "";
            short gendor = 3;
            string image = "";
            string address = "";
            int nationality = -1;
            DateTime dateOfBirth = DateTime.Now;
            if (Data_Layer.clsPersonData.FindPersonByNationalno(ref id,  nationalno, ref firstName,
                ref secondName, ref thirdName, ref lastName, ref phone, ref email,
                ref gendor, ref image, ref address, ref dateOfBirth, ref nationality))
            {
                return new clsPerson(id, nationalno, firstName, secondName,
                    thirdName,
                    lastName, phone, email, gendor,
                    image, address, nationality, dateOfBirth);
            }
            return null;

        }
        private void SetCountryData()
        {
            Country = clsCountry.FindCountryByID(Nationality);
        }
        private bool _UpdatePerson()
        {
            return Data_Layer.clsPersonData.UpdatePerson(ID, Nationalno, FirstName,
                SecondName,
                ThirdName, LastName,
                Phone, Email, Gendor, DateOfBirth, Image, Address, Nationality);
        }
       public bool Save()
        {
            switch (Mode)
            {
                case _Mode.Add:
                {
                    if (_AddNewPerson())
                    {
                            SetCountryData();
                        Mode = _Mode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
            }
                case _Mode.Update:
                    {
                        SetCountryData();
                        return _UpdatePerson();

                    }
            }
            
            return false;
            }
        public static bool DeletePerson(int id)
        {
            return Data_Layer.clsPersonData.Delete(id);
        }
        public static bool IsPersonExist(int id)
        {
            return Data_Layer.clsPersonData.IsPersonExist(id);
        }
        public static bool IsPersonExist(string nationalno)
        {
            return Data_Layer.clsPersonData.IsPersonExist(nationalno);
        }

    }
                }
            
               
      