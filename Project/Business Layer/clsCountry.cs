using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsCountry
    {
     public int CountryID { get; set; }
      public  string CountryName { get; set; }
      public  clsCountry()
        {
            CountryID = -1;
            CountryName = "";
        }
        clsCountry(int countryID, string countryName)
        {
            CountryID = countryID;
            CountryName = countryName;
        }
        public static clsCountry FindCountryByID(int countryID)
        {
            string countryName = "";
        return (Data_Layer.clsCountryData.GetCountryInfoByID(countryID, ref countryName)) ? new clsCountry(countryID, countryName) 
                : null;





        }
        public static clsCountry FindCountryByCountryName(string countryName)
        {
            int countryID = -1;
            return (Data_Layer.clsCountryData.GetCountryInfoByCountryName(ref countryID, countryName)) ? new clsCountry(countryID, countryName)
                    : null;





        }
        public static DataTable GetAllCountries()
        {
            return Data_Layer.clsCountryData.GetAllCountries();
        }

    }
    }

