using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
     public class clsInternationalLicenses : clsApplication
    {
        public clsDriver DriverInfo;
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

       public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }

        public int IssuedUsingLocalLicenseID { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public bool IsActive { get; set; }

     






        public clsInternationalLicenses()
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            InternationalLicenseID = -1;
            DriverID = -1;
            IssuedUsingLocalLicenseID = -1;
            IsActive = false;
            IssueDate = DateTime.Now;
            ExpirationDate= DateTime.Now;
            

        }

        public clsInternationalLicenses(int ApplicationID, int ApplicantPersonID,
          DateTime ApplicationDate,
           enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
           float PaidFees, int CreatedByUserID,
           int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID,
          DateTime IssueDate, DateTime ExpirationDate, bool IsActive)

        {
          
            base.ApplicationID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            base.UpdatePersonInfo(
                );
            base.UpdateUserInfo();
            base.UpdateApplicationtypeInfo();
            _UpdateDriverInfo();


            Mode = enMode.Update;
        }
        public static clsInternationalLicenses FindInternationalLicenseByinternationalLicenseID(int internationalLicenseID)
        {
            int applicationID = -1;
            int driverID = -1; int issuedUsingLocalLicenseID = -1;
            DateTime issueDate = DateTime.Now; DateTime expirationDate = DateTime.Now;
            bool isActive = true; int createdByUserID = 1;
            bool IsFound = Data_Layer.InternationalLicensData.FindInternationalLicenseByID(internationalLicenseID,
                ref applicationID, ref driverID, ref issuedUsingLocalLicenseID, ref issueDate,ref  expirationDate,ref  isActive, ref createdByUserID);
            if (IsFound == true)
            {
                clsApplication Application = clsApplication.FindApplication(applicationID);
                if (Application != null)
                {
                  return new clsInternationalLicenses(Application.ApplicationID,
                    Application.ApplicantPersonID,
                                     Application.ApplicationDate,
                                    (enApplicationStatus)Application.ApplicationStatus, Application.LastStatusDate,
                                     Application.PaidFees, Application.CreatedByUserID,
                                     internationalLicenseID, driverID, issuedUsingLocalLicenseID,
                                        issueDate,expirationDate, isActive);



                }
            }
            return null;
        }

        private void _UpdateDriverInfo()
        {
            this.DriverInfo = clsDriver.FindDriverbyDriverID(this.DriverID);
        }

        public static DataTable GetDriverInternationalLicenses(int driverID)
        {
            return Data_Layer.InternationalLicensData.GetDriverInternationalLicenses(driverID);
        }
        public bool UpdateInternationalLicense()
        {
            return Data_Layer.InternationalLicensData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID,
                this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID
               );
        }






        public bool AddNewInternationalLicens()
        {
            this.InternationalLicenseID= Data_Layer.InternationalLicensData.AddNewInternationalLicens(this.ApplicationID, this.
                DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            return (InternationalLicenseID != -1);
        }

        public  static int GetActiveInternationalLicensesByDriverID(int driverID)
        {
            return Data_Layer.InternationalLicensData.GetActiveInternationalLicensesByDriverID(driverID);
        }
        public static  bool HasActiveInternationalLicense(int driverID)
        {
            return GetActiveInternationalLicensesByDriverID(driverID) != -1;
        }

        public bool Save()
        {
            if (!base.Save())
                return false;

            switch (Mode)
            {

                case enMode.AddNew:
                    {

                      if (this.AddNewInternationalLicens())
                        {
                            Mode = enMode.Update;
                            _UpdateDriverInfo();
                            return true;

                        }
                        else
                        {
                            return false;
                        }

                    }
                case enMode.Update:
                    {
                        if (this.UpdateInternationalLicense())
                        {

                            _UpdateDriverInfo();
                            return true;
                        }
                        return false;
                    }


            }

            return false;





        }


























    }
}
