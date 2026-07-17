using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Business_Layer.clsApplication;

namespace Business_Layer
{
    public  class clsApplication
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };

        public enMode Mode = enMode.AddNew;
        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };

        public int ApplicationID { set; get; }
        public int ApplicantPersonID { set; get; }
        public clsPerson PersonInfo;
        public string ApplicantFullName
        {
            get
            {
                return PersonInfo.GetFullName();
            }
        }
        public DateTime ApplicationDate { set; get; }
        public int ApplicationTypeID { set; get; }
        public clsApplicationtype ApplicationTypeInfo;
        public enApplicationStatus ApplicationStatus { set; get; }
        public string StatusText
        {
            get
            {

                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }

        }
        public DateTime LastStatusDate { set; get; }
        public float PaidFees { set; get; }
        public int CreatedByUserID { set; get; }
        public clsUser CreatedByUserInfo;
        protected bool UpdatePersonInfo()
        {
            PersonInfo = clsPerson.FindPersonByID(ApplicantPersonID);
            return (PersonInfo != null);
        }
       protected bool UpdateApplicationtypeInfo()
        {
            ApplicationTypeInfo = clsApplicationtype.Find(ApplicationTypeID);
            return (ApplicationTypeInfo != null);
        }
        protected bool UpdateUserInfo()
        {
            CreatedByUserInfo = clsUser.FindUser(CreatedByUserID);
            return (CreatedByUserInfo != null); 

        }
      public clsApplication()
        {
            Mode = enMode.AddNew;
            ApplicationID = -1;
            ApplicantPersonID = -1;
            this.ApplicationDate= DateTime.Now;
            ApplicationTypeID = -1;
            ApplicationStatus = enApplicationStatus.New;
            LastStatusDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;


        }

        private clsApplication(
     int applicationID,
     int applicantPersonID,
     DateTime applicationDate,
     int applicationTypeID,
     enApplicationStatus applicationStatus,
     DateTime lastStatusDate,
    float paidFees,
     int createdByUserID
   )
        {
            Mode = enMode.Update;
            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            ApplicationDate = applicationDate;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            UpdatePersonInfo();
            UpdateUserInfo();
            UpdateApplicationtypeInfo();
        }
        public bool Delete()
        {
            return Data_Layer.clsApplicationdata.DeleteApplication(this.ApplicationID);
        }

     public static clsApplication FindApplication(int applicationID)
        {

            int applicantPersonID = -1;
            DateTime applicationDate = DateTime.Now;
    int applicationTypeID = -1;
            byte applicationStatus = 0;      
            DateTime lastStatusDate = DateTime.Now;
           float paidFees = 0;
            int createdByUserID = -1;

            if(Data_Layer.clsApplicationdata.FindApplication(applicationID,ref applicantPersonID,ref applicationDate
                , ref applicationTypeID,ref applicationStatus,ref lastStatusDate,ref  paidFees, ref createdByUserID))
            {
                return new clsApplication(
    applicationID,
    applicantPersonID,
    applicationDate,
    applicationTypeID,
    ( enApplicationStatus)applicationStatus,
    lastStatusDate,
    paidFees,
    createdByUserID
    );
            }


            return null;







        }
        private  bool _UpdateApplication()
        {

           if(Data_Layer.clsApplicationdata.UpdateApplication(ApplicationID,ApplicantPersonID,ApplicationDate,
              ApplicationTypeID, (byte)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)){
                UpdateApplicationtypeInfo(); UpdatePersonInfo(); UpdateUserInfo();
                
                    return true;
                }
            return false;

        }






        public bool SetComplete()
        {
            return Data_Layer.clsApplicationdata.UpdateStatus(this.ApplicationID,3);
        }

       static  public bool CancelApplication(int applicationID)
        {
            return Data_Layer.clsApplicationdata.UpdateStatus(applicationID, 2);
        }















        private bool _AddNewApplication()
        {
           this.ApplicationID= Data_Layer.clsApplicationdata.AddNewApplication(ApplicantPersonID,ApplicationDate
               ,ApplicationTypeID, (byte)ApplicationStatus, LastStatusDate,PaidFees, CreatedByUserID);
            if (this.ApplicationID != -1)
            {
                UpdateApplicationtypeInfo();
                UpdatePersonInfo();
                UpdateUserInfo();
                
                    return true;
                

            }
            return false;
    }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                       if(this._AddNewApplication())
                        {
                            Mode = enMode.Update;
                            return true;

                        }
                        else
                        {
                            return false;
                        }
                        
                    }
                case enMode.Update:
                    {
                        return this._UpdateApplication();
                    }








            }
            return false;
        }


        public static DataTable GetALlApplication()
        {
            return Data_Layer.clsApplicationdata.GetALlApplication();
        }
        public static int  GetActiveApplicationIDForLicenseClass(int personID, int applicationTypeID,
            int licenseClassID)
        {

            return Data_Layer.clsApplicationdata.GetActiveApplicationIDForLicenseClass(personID
                ,applicationTypeID, licenseClassID);




        }



    }


   











}
