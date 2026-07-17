using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using static Business_Layer.clsLocalDrivingLicenseApplication;

namespace Business_Layer
{
  public  class clsTestAppointment
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID { set; get; }
        public clsTestType.enTestType TestTypeID { set; get; }
        public int LocalDrivingLicenseApplicationID { set; get; }
        public DateTime AppointmentDate { set; get; }
        public float PaidFees { set; get; }
        public int CreatedByUserID { set; get; }
        public bool IsLocked { set; get; }
         public int RetakeTestApplicationID { set; get; }
         public clsApplication RetakeTestAppInfo { set; get; }

        /* public int TestID
         {
             get { return _GetTestID(); }

         }*/

       public clsTestAppointment()
        {
            Mode = enMode.AddNew;
            TestAppointmentID = -1;
            TestTypeID = clsTestType.enTestType.VisionTest;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = -1;




        }
        private void _UpdateRetakeInfo()
        {
            RetakeTestAppInfo = clsApplication.FindApplication(RetakeTestApplicationID);
        }


  private clsTestAppointment( int testAppointmentID,
    clsTestType.enTestType testTypeID,
    int localDrivingLicenseApplicationID,
    DateTime appointmentDate,
    float paidFees,
    int createdByUserID,
    bool isLocked, int   retakeTestApplicationID)

           
      {
           Mode = enMode.Update;
            TestAppointmentID= testAppointmentID;
            TestTypeID= testTypeID;
            LocalDrivingLicenseApplicationID= localDrivingLicenseApplicationID;
            AppointmentDate= appointmentDate;
            PaidFees= paidFees;
            CreatedByUserID= createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID= retakeTestApplicationID;
            _UpdateRetakeInfo();




        }


       public static clsTestAppointment FindTestAppointment(int testAppointmentID)
        {

        
            
          int testTypeID = -1;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            float paidFees = 0.0f;
            int createdByUserID = -1;
            bool isLocked = false;
          int  retakeTestApplicationID = -1;

            if (Data_Layer.clsTestAppointmentData.FindTestAppointment(testAppointmentID,ref testTypeID,
                ref localDrivingLicenseApplicationID
                ,ref appointmentDate,ref  paidFees, ref createdByUserID,ref  isLocked, ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID,(clsTestType.enTestType) testTypeID,
                    localDrivingLicenseApplicationID, appointmentDate, paidFees,
                    createdByUserID, isLocked, retakeTestApplicationID);
            }


            return null;




        }



        private bool _UpdateTestAppointment()
        {
            return Data_Layer.clsTestAppointmentData.UpdateTestAppointment(TestAppointmentID, (int)TestTypeID,
                LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked , 
                RetakeTestApplicationID
                );
        }


        private bool _AddNewTestAppointment()
        {
            TestAppointmentID = Data_Layer.clsTestAppointmentData.AddNewTestAppointment((int)TestTypeID
                , LocalDrivingLicenseApplicationID,
                AppointmentDate, PaidFees, CreatedByUserID,IsLocked, RetakeTestApplicationID);
            return (TestAppointmentID != -1);


        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewTestAppointment())
                        {

                            Mode = enMode.Update;
                            return true;
                            _UpdateRetakeInfo();


                        }
                        else
                        {
                            return false;
                        }
                    } case enMode.Update:
                    {
                       if(_UpdateTestAppointment())
                        {
                            _UpdateRetakeInfo();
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
        static public DataTable GetTestAppointmentsByApplicationAndTestType(int localDrivingLicenseApplicationID,
           clsTestType.enTestType testTypeID)
        {
            return Data_Layer.clsTestAppointmentData.GetTestAppointmentsByApplicationAndTestType
                (localDrivingLicenseApplicationID,
                (int)
                testTypeID);

        }
        static public DataTable GetTestAppointments()
        {
            return Data_Layer.clsTestAppointmentData.GetTestAppointments();
        }
        public  int GetTestID()
        {
            return Data_Layer.clsTestAppointmentData.GetTestID(this.TestAppointmentID);
        }

    }
}
