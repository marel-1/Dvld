using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
  public class clsDriver
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

   

        public int DriverID { set; get; }
        public int PersonID { set; get; }
        public int CreatedByUserID { set; get; }
        public DateTime CreatedDate { set; get; }
        public clsPerson PersonInfo;
        private void _UpdatePersonInfo()
        {
            PersonInfo = clsPerson.FindPersonByID(PersonID);
        }
        public clsDriver()

        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;
            Mode = enMode.AddNew;

        }

       private clsDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)

        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;
            _UpdatePersonInfo();

            Mode = enMode.Update;
        }
        public static clsDriver FindDriverbyPersonID(int PersonID)
        {
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;
            int DriverID = -1;
            if (Data_Layer.clsDriverData.FindDriverbyPersonID(ref DriverID,PersonID,ref CreatedByUserID,ref CreatedDate))
            {
                return new clsDriver(
                   DriverID,
                   PersonID,
                   CreatedByUserID,
                   CreatedDate
               );

            }
            return null;

        }

        public static clsDriver FindDriverbyDriverID(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (Data_Layer.clsDriverData.FindDriverbyDriveID(
                DriverID,
                ref PersonID,
                ref CreatedByUserID,
                ref CreatedDate))
            {
                return new clsDriver(
                    DriverID,
                    PersonID,
                    CreatedByUserID,
                    CreatedDate
                );
            }

            return null;
        }

        private bool _AddNew()
        {
            this.DriverID = Data_Layer.clsDriverData.AddNewDriver(
                this.PersonID,
                this.CreatedByUserID,
                this.CreatedDate
            );

            return (this.DriverID != -1);
        }
         public static DataTable GetAllDrivers()
        {
            return Data_Layer.clsDriverData.GetAllDrivers();
        }
        private bool _Update()
        {
            return Data_Layer.clsDriverData.UpdateDriver(
                this.DriverID,
                this.PersonID,
                this.CreatedByUserID,
                this.CreatedDate
            );
        }
       public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }



    }
}
