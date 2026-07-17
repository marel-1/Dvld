using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int DetainID { set; get; }
        public int LicenseID { set; get; }
        public DateTime DetainDate { set; get; }

        public float FineFees { set; get; }
        public int CreatedByUserID { set; get; }
        public clsUser CreatedByUserInfo { set; get; }
        public bool IsReleased { set; get; }
        public DateTime ReleaseDate { set; get; }
        public int ReleasedByUserID { set; get; }
        public clsUser ReleasedByUserInfo { set; get; }
        public int ReleaseApplicationID
        {
            set; get;
        }
        private void _UpdateCreatedByUserInfo()
        {
            CreatedByUserInfo = clsUser.FindUser(ReleasedByUserID);
        }

        public clsDetainedLicense()

        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.MaxValue;
            this.ReleasedByUserID = 0;
            this.ReleaseApplicationID = -1;



            Mode = enMode.AddNew;

        }

        public clsDetainedLicense(int DetainID,
            int LicenseID, DateTime DetainDate,
            float FineFees, int CreatedByUserID,
            bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)

        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;

            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            Mode = enMode.Update;
            _UpdateCreatedByUserInfo();
        }

        private bool _UpdateDetainedLicense()
        {
            return Data_Layer.clsDetainedLicense.UpdateDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID);
        }
     public static DataTable GetAllDetainedLicenses()
        {
            return Data_Layer.clsDetainedLicense.GetAllDetainedLicenses();
        }
        private bool _AddNewDetainedLicense()
        {
            this.DetainID = Data_Layer.clsDetainedLicense.AddNewDetainedLicense(LicenseID, DetainDate, FineFees, CreatedByUserID);
            return (this.DetainID != -1);
        }

        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {
            int DetainID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.MaxValue;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (Data_Layer.clsDetainedLicense.GetDetainedLicenseInfoByLicenseID(LicenseID,
            ref DetainID, ref DetainDate,
            ref FineFees, ref CreatedByUserID,
            ref IsReleased, ref ReleaseDate,
            ref ReleasedByUserID, ref ReleaseApplicationID))

                return new clsDetainedLicense(DetainID,
                     LicenseID, DetainDate,
                     FineFees, CreatedByUserID,
                     IsReleased, ReleaseDate,
                     ReleasedByUserID, ReleaseApplicationID);
            else
                return null;

        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return Data_Layer.clsDetainedLicense.IsLicenseDetained(LicenseID);
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ReleaseApplicationID)
        {
            return Data_Layer.clsDetainedLicense.ReleaseDetainedLicense(this.DetainID,
                   ReleasedByUserID, ReleaseApplicationID);
        }





        public bool Save()
        {
            switch (this.Mode)
            {


                case enMode.AddNew:
                    {
                        if (this._AddNewDetainedLicense())
                        {
                            Mode = enMode.Update;
                            this._UpdateCreatedByUserInfo();
                            return true;
                        }
                        else
                        {
                            return false;
                        }




                    }
                case enMode.Update:
                    {

                        if (this._AddNewDetainedLicense())
                        {

                            this._UpdateCreatedByUserInfo();
                            return true;
                        }
                        else
                        {
                            return false;

                        }








                    }








            }













            return false;

        }
    }
}