using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsTest
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TestID { set; get; }
        public int TestAppointmentID { set; get; }
        public clsTestAppointment TestAppointmentInfo { set; get; }
        public bool TestResult { set; get; }
        public string Notes { set; get; }
        public int CreatedByUserID { set; get; }
        private clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            Mode = enMode.Update;
            TestID = testID;
            TestAppointmentID = testAppointmentID;

            TestResult = testResult;
            Notes = notes;
            _UpdateTestAppointmentInfo();
            CreatedByUserID = createdByUserID;
        }
        public clsTest()
        {
            Mode = enMode.AddNew;
            TestID = -1;
            TestAppointmentID = -1;

            TestResult = false;
            Notes = "";

            CreatedByUserID = -1;
        }
        public static clsTest FindTestByTestID(int testid)
        {
            int testAppointmentID = -1;

          bool testResult = false;
            string notes = "";

            int createdByUserID = -1;
           if( Data_Layer.TestData.FindTestByTestID(testid,ref testAppointmentID,ref testResult,ref notes,ref createdByUserID))
            {
                return new clsTest(testid, testAppointmentID, testResult, notes, createdByUserID);
            }
            else
            {
                return null;
            }

        }
        public static clsTest FindTestByByPersonAndTestTypeandLicenseClass(int PersonID, int LicenseClassID, 
            int TestTypeID)
        {
            int testAppointmentID = -1;
            int testid = -1;
            bool testResult = false;
            string notes = "";

            int createdByUserID = -1;

           if (Data_Layer.TestData.GetLastTestByPersonAndTestTypeandLicenseClass(PersonID,
               LicenseClassID,TestTypeID,ref testid,ref testAppointmentID,
               ref testResult,ref notes,ref createdByUserID))
            {
                return new clsTest(testid, testAppointmentID, testResult, notes, createdByUserID);
            }
            else
            {
                return null;
            }
        }
        private void _UpdateTestAppointmentInfo()
        {
            TestAppointmentInfo = clsTestAppointment.FindTestAppointment(TestAppointmentID);
        }

        private bool _UpdateTest()
        {
            return Data_Layer.TestData.UpdateTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }
        private bool _AddNewTest()
        {
            TestID = Data_Layer.TestData.AddNewTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);
            return (TestID != -1);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (this._AddNewTest())
                        {
                            _UpdateTestAppointmentInfo();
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
                        if (_UpdateTest())
                        {
                            _UpdateTestAppointmentInfo();
                            return true;
                        }
                        return false;
                    }



            }
            return false;
        }
    }
}