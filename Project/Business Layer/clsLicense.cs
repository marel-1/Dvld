using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Data_Layer;

namespace Business_Layer
{
 public class clsLicense
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };

      public int LicenseID {  get; set; }
     public  int DriverID { get; set; }
    public   int ApplicationID { get; set; }
    public    int LicenseClass { get; set; }
        public DateTime IssueDate { set; get; }
        public DateTime ExpirationDate { set; get; }
        public string Notes { set; get; }

        public clsLicenseClass licenseClassInfo { get; set; }
       public bool IsActive { get; set; }
       public float PaidFees {  get; set; }
        public enIssueReason IssueReason
        {
            set; get;
        }
        public int CreatedByUserID { set; get; }
        public string IssueReasonText
        {
            get { return _GetIssueReasonText(); }
        }



        private string _GetIssueReasonText()
        {
            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    {
                        return "First Time";
                    }
                case enIssueReason.Renew:
                    {
                        return "ReNew";
                    }
                case enIssueReason.LostReplacement:
                    {
                        return "Lost Replacement";
                    }
                case enIssueReason.DamagedReplacement:
                    {
                        return "Damaged Replacement";
                    }

            }
            return "";
        }
       public clsDriver DriverInfo {  get; set; }
        public clsDetainedLicense DetainedLicenseInfo { get; set; }
        private void _UpdateDetainedLicenseInfo()
        {
            DetainedLicenseInfo = clsDetainedLicense.FindByLicenseID(LicenseID);
        }
        public clsLicense()

        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;

        }

       private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
           DateTime IssueDate, DateTime ExpirationDate, string Notes,
           float PaidFees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)

        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.LicenseClass= LicenseClassID;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            _UpdatelicenseClassInfo();
            _UpdateDetainedLicenseInfo();
            DriverInfo =clsDriver.FindDriverbyDriverID(this.DriverID);

            Mode = enMode.Update;
        }
      
        public bool IsDetained
        {
            get { return clsDetainedLicense.IsLicenseDetained(LicenseID); }
        }
        private void _UpdatelicenseClassInfo()
        {
            licenseClassInfo = clsLicenseClass.Find(LicenseClass);
        }
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (Data_Layer.clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1);
        }
        public static clsLicense Find(int LicenseID)
        {
            int DriverID = -1;
            int ApplicationID = -1;
            int LicenseClassID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            bool IsActive = false;
            float PaidFees = 0;
            int CreatedByUserID = -1;
            byte IssueReason = 0;

            if (Data_Layer.clsLicenseData.FindLicense(
                LicenseID,
                ref DriverID,
                ref ApplicationID,
                ref LicenseClassID,
                ref IssueDate,
                ref ExpirationDate,
                ref Notes,
                ref IsActive,
                ref PaidFees,
                ref CreatedByUserID,
                ref IssueReason))
            {
                return new clsLicense(
                    LicenseID,
                    ApplicationID,
                    DriverID,
                    LicenseClassID,
                    IssueDate,
                    ExpirationDate,
                    Notes,
                    PaidFees,
                    IsActive,
                    (enIssueReason)IssueReason,
                    CreatedByUserID
                );
            }

            return null;
        }
        public bool  IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
       public clsLicense ReNewLicense(int CreatedByUserID, string Notes)
        {
            clsApplication Application = new clsApplication();
           Application.ApplicantPersonID = this.DriverInfo.PersonID;
          Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
           Application.PaidFees =(float) (clsApplicationtype.Find((int)clsApplication.enApplicationType.RenewDrivingLicense)).Fees;
           Application.CreatedByUserID = CreatedByUserID;
         

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;

            int DefaultValidityLength = this.licenseClassInfo.DefaultValidityLenght;

            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefaultValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.licenseClassInfo.PaidFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;


            if (!NewLicense.Save())
            {
                return null;
            }

            
            DeactivateCurrentLicense();

            return NewLicense;
        }


        public bool DeactivateCurrentLicense()
        {
            return Data_Layer.clsLicenseData.DeactivateLicense(this.LicenseID);
        }
        private bool _Update()
        {
            return Data_Layer.clsLicenseData.UpdateLicense(
                this.LicenseID,
                this.DriverID,
                this.ApplicationID,
                this.LicenseClass,
                this.IssueDate,
                this.ExpirationDate,
                this.Notes,
                this.IsActive,
                this.PaidFees,
                this.CreatedByUserID,
                (byte)this.IssueReason
            );
        }
        private bool _AddNew()
        {
            this.LicenseID = Data_Layer.clsLicenseData.AddNewLicense(
                this.DriverID,
                this.ApplicationID,
                this.LicenseClass,
                this.IssueDate,
                this.ExpirationDate,
                this.Notes,
                this.IsActive,
                this.PaidFees,
                this.CreatedByUserID,
                (byte)this.IssueReason
            );

            return (this.LicenseID != -1);
        }
        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.AddNew:
                    {
                        if (this._AddNew())
                        {
                            this.Mode = enMode.Update;
                            _UpdatelicenseClassInfo();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        if (_Update())
                        {
                            this._UpdatelicenseClassInfo();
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
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {

            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);

        }
        public static DataTable GetALlLicensesByDriverID(int DriverID)
        {
            return clsLicenseData.GetALlLicensesByDriverID(DriverID);
        }





        public clsLicense Replace(enIssueReason IssueReason, int CreatedByUserID,int ApplicationTypeID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.ApplicationDate= DateTime.Now;
            Application.ApplicationTypeID= ApplicationTypeID;
            Application.PaidFees = (float)(clsApplicationtype.Find(ApplicationTypeID).Fees);
            Application.LastStatusDate = DateTime.Now;
            Application.CreatedByUserID = CreatedByUserID;
            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.IssueReason= IssueReason;
            NewLicense.IssueDate= DateTime.Now;
             NewLicense.DriverID = this.DriverID;
            NewLicense.PaidFees = 0;
            NewLicense.LicenseClass = this.LicenseClass;
               NewLicense.Notes = this.Notes;
             NewLicense.IsActive = true;
            NewLicense.CreatedByUserID = CreatedByUserID;
            NewLicense.ExpirationDate = this.ExpirationDate;
            if (!NewLicense.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();
            return NewLicense;

        }




        public int Detain(float FineFess, int CreatedByUserID)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();
            detainedLicense.FineFees = FineFess;
            detainedLicense.DetainDate= DateTime.Now;
            detainedLicense.CreatedByUserID= CreatedByUserID;
            detainedLicense.LicenseID = this.LicenseID;
            if (!detainedLicense.Save())
                return -1;
            return detainedLicense.DetainID;



        }
        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {

           
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees =(float) clsApplicationtype.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            Application.CreatedByUserID = ReleasedByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = Application.ApplicationID;


            return this.DetainedLicenseInfo.ReleaseDetainedLicense(ReleasedByUserID, Application.ApplicationID);

        }




    }
}
