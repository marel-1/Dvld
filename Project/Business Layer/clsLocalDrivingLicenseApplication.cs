using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum eMode { AddNew = 0, Update = 1 };
        public eMode LocalDrivingLicenseApplicationMode = eMode.AddNew;

        public int LocalDrivingLicenseApplicationID { set; get; }
        public int LicenseClassID { set; get; }
        public clsLicenseClass LicenseClassInfo;
        public clsLocalDrivingLicenseApplication()
        {
            LocalDrivingLicenseApplicationMode= eMode.AddNew;
            LocalDrivingLicenseApplicationID = -1;
            LicenseClassID = -1;
            base.Mode = enMode.AddNew;
            LocalDrivingLicenseApplicationMode = eMode.AddNew;

        }
        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,
            int ApplicationID, int ApplicantPersonID,
           DateTime ApplicationDate, int ApplicationTypeID,
            enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
            float PaidFees, int CreatedByUserID, int licenseClassID)

        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID; 
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = licenseClassID;
            base.Mode =enMode.Update;


            LocalDrivingLicenseApplicationMode = eMode.Update;
            base.UpdateApplicationtypeInfo();
            base.UpdateUserInfo();
            base.UpdatePersonInfo();
            _UpdateLicenseClassInfo();
        }
      public  clsTest GetLastTestPerTestType(clsTestType.enTestType testType)
        {
            return clsTest.FindTestByByPersonAndTestTypeandLicenseClass(this.ApplicantPersonID,
                this.LicenseClassID, (int)testType);
        }
        public bool IsThereanActiveTestAppointment(clsTestType.enTestType testType)
        {
            return Data_Layer.LocalDrivingLicenseApplicationData.IsThereanActiveTestAppointment(LocalDrivingLicenseApplicationID, (int)testType);
        }
        private void _UpdateLicenseClassInfo()
        {
            this.LicenseClassInfo = clsLicenseClass.Find(LicenseClassID);
        }
        public static  clsLocalDrivingLicenseApplication FindByLocalDrivingLicenseApplicationID(int
            localDrivingLicenseApplicationID)
        {
           int licenseClassID = -1;
            int applicationID = -1;

            bool found = Data_Layer.LocalDrivingLicenseApplicationData.FindByLocalDrivingLicenseApplicationID(localDrivingLicenseApplicationID, ref
                licenseClassID, ref applicationID);
            if (found)
            {

                clsApplication Application = clsApplication.FindApplication(applicationID);
                
                

                    return new clsLocalDrivingLicenseApplication(
                 localDrivingLicenseApplicationID, Application.ApplicationID,
                  Application.ApplicantPersonID,
                                   Application.ApplicationDate, Application.ApplicationTypeID,
                                  (enApplicationStatus)Application.ApplicationStatus, Application.LastStatusDate,
                                   Application.PaidFees, Application.CreatedByUserID, licenseClassID);












                

            }
            return null;
        }
        public static clsLocalDrivingLicenseApplication FindByApplicationiD(int applicationID)
        {
            int
            localDrivingLicenseApplicationID = -1;
            int licenseClassID = -1;
           

            bool found = Data_Layer.LocalDrivingLicenseApplicationData.FindByApplicationID(ref localDrivingLicenseApplicationID, ref
                licenseClassID,  applicationID);
            if (found)
            {

                clsApplication Application = clsApplication.FindApplication(applicationID);



                return new clsLocalDrivingLicenseApplication(
             localDrivingLicenseApplicationID, Application.ApplicationID,
              Application.ApplicantPersonID,
                               Application.ApplicationDate, Application.ApplicationTypeID,
                              (enApplicationStatus)Application.ApplicationStatus, Application.LastStatusDate,
                               Application.PaidFees, Application.CreatedByUserID, licenseClassID);














            }
            return null;
        }


       public bool DoesPassTestType(clsTestType.enTestType testType)
        {
            return Data_Layer.LocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID,
                (int)testType);
        }
        public bool PassedAllTests()
        {
            return GetPassedTestCount() == 3;
        }
        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.ApplicantPersonID, this.LicenseClassID);
        }


        public static DataTable GetAllLocalDrivingLicenseApplication()
        {

            return Data_Layer.LocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplication();
        }
        private bool _Update()
        {
            return Data_Layer.LocalDrivingLicenseApplicationData.Update(LocalDrivingLicenseApplicationID,
                LicenseClassID
                , ApplicationID);
        }
        private bool _AddNew()
        {
            LocalDrivingLicenseApplicationID = Data_Layer.LocalDrivingLicenseApplicationData.
                AddNewLocalDrivingLicenseApplication(LicenseClassID, ApplicationID);
            return (LocalDrivingLicenseApplicationID != -1);
        }

        public bool Save()
        {
            if (base.Save() == false)
                return false;

            switch (LocalDrivingLicenseApplicationMode)
            {
                case eMode.AddNew:
                    {
                        if (this._AddNew())
                        {
                            LocalDrivingLicenseApplicationMode = eMode.Update;
                            _UpdateLicenseClassInfo();
                            return true;

                        }
                        else
                        {
                            return false;
                        }

                    }
                case eMode.Update:
                    {
                        if (this._Update())
                        {
                            _UpdateLicenseClassInfo();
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
        public byte GetPassedTestCount()
        {

            return Data_Layer.TestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);





        }
       public bool Delete()
        {
            bool isLocalDrivingLicenseApplicationDeleted = Data_Layer.LocalDrivingLicenseApplicationData
                .DeleteLocalDrivingLicenseApplication
                 (this.LocalDrivingLicenseApplicationID);
            if (!isLocalDrivingLicenseApplicationDeleted)
                return false;
            return base.Delete();

        }
        public  bool DoesAttendTestType(clsTestType.enTestType testType)
        {
            return Data_Layer.LocalDrivingLicenseApplicationData.DoesAttendTestType(LocalDrivingLicenseApplicationID, (int)testType);
        }
        public  byte TotalTrialsPerTest(clsTestType.enTestType testType)
        {
          
            return Data_Layer.LocalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)testType);

        }

      public int IssueLicenseForTheFirstTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;
            clsDriver driver = clsDriver.FindDriverbyPersonID(this.ApplicantPersonID);
            if (driver == null)
            {
                driver = new clsDriver();
                driver.PersonID= this.ApplicantPersonID;
                driver.CreatedByUserID= CreatedByUserID;
              if(driver.Save())
                {
                    DriverID= driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = driver.DriverID;
            }
            clsLicense License = new clsLicense();
            License.ApplicationID = this.ApplicationID;
            License.DriverID = DriverID;
            License.LicenseClass = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLenght);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClassInfo.PaidFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = CreatedByUserID;

            if (License.Save())
            {
                
               this.SetComplete();

                return License.LicenseID;
            }

            else
                return -1;


        }
      }
}