using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
 public class clsLicenseClass
    {
        public int LicenseClassID { get; set; }
      public string ClassName { get; set; }
        public string ClassDescription { get; set; }
      public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidityLenght { get; set; }

        public float PaidFees { set; get; }



        private clsLicenseClass(int licenseClassID, string className, string classDescription,
           byte minimumAllowedAge, byte defaultValidityLenght, float paidFees)
        {
            LicenseClassID = licenseClassID;
            ClassName= className;
            ClassDescription= classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLenght= defaultValidityLenght;
            PaidFees = paidFees;

        }


       public static clsLicenseClass Find(int licenseClassID)
        {
            string className = "";
            string classDescription = "";
            byte minimumAllowedAge = 0;
            byte defaultValidityLenght = 0;
            float paidFees = 0f;

            if(Data_Layer.LicenseClass.FindLicenseClassByClassID(licenseClassID,ref className,ref classDescription,
               ref  minimumAllowedAge,ref  defaultValidityLenght, ref paidFees)){
                return new clsLicenseClass(licenseClassID,className,classDescription,
                    minimumAllowedAge,defaultValidityLenght, paidFees);
            }
            return null;


        }
        public static clsLicenseClass Find(string className)
        {
            int licenseClassID = -1;
          
            string classDescription = "";
            byte minimumAllowedAge = 0;
            byte defaultValidityLenght = 0;
            float paidFees = 0f;

            if (Data_Layer.LicenseClass.FindLicenseClassbyClassName(ref licenseClassID,  className, ref classDescription,
               ref minimumAllowedAge, ref defaultValidityLenght, ref paidFees))
            {
                return new clsLicenseClass(licenseClassID, className, classDescription,
                    minimumAllowedAge, defaultValidityLenght, paidFees);
            }
            return null;


        }
        public static    DataTable GetLicenseClasses()
        {
            return Data_Layer.LicenseClass.GetLicenseClasses();
        }







    }
}
