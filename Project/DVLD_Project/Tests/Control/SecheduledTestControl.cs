using Business_Layer;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Tests.Control
{
    public partial class SecheduledTestControl : UserControl
    {
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
   
        private int _TestID = -1;
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID = -1;
        public int TestID{ get { return _TestID; } }
      private  clsLocalDrivingLicenseApplication _LocalDrivingLicense;
        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;
                _UpdateTestTypeLabelAndImage();


            }
        }
        private void _UpdateTestTypeLabelAndImage()
        {
            switch (_TestTypeID)
            {

                case clsTestType.enTestType.VisionTest:
                    {
                        Testtypetxt.Text = "Vision Test";
                        TestTypeImage.Image = Resources.eye_test; break;
                    }
                case clsTestType.enTestType.WrittenTest:
                    {
                        Testtypetxt.Text = "Written Test";
                        TestTypeImage.Image = Resources.write; break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        Testtypetxt.Text = "Street Test";
                        TestTypeImage.Image = Resources.driving_school; break;
                    }
            }




        }
        public SecheduledTestControl()
        {
            InitializeComponent();
        }

      public bool LoadData(int TestAppointmentID,clsTestType.enTestType testTypeid)
        {
            TestTypeID = testTypeid;
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointment.FindTestAppointment(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show(
       "Test Appointment not found.",
       "Error",
       MessageBoxButtons.OK,
       MessageBoxIcon.Error
   );
               
                return false;

            }
           

               
            _LocalDrivingLicense = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID
                (_TestAppointment.LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicense == null)
            {
                MessageBox.Show(
     "Local Driving License  was not found.",
     "Error",
     MessageBoxButtons.OK,
     MessageBoxIcon.Error);
               
                return false;

            }
            LocalApplactionIdtxt.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            txtclass.Text = _LocalDrivingLicense.LicenseClassInfo.ClassName;
            Nametxt.Text = _LocalDrivingLicense.ApplicantFullName;
            Trialtxt.Text = _LocalDrivingLicense.TotalTrialsPerTest(_TestTypeID).ToString();
            Datetxt.Text = _LocalDrivingLicense.ApplicationDate.ToString();
            Feestxt.Text = _LocalDrivingLicense.PaidFees.ToString();
           
            _TestID = _TestAppointment.GetTestID();
            if (TestID == -1)
            {
                TestIDtxt.Text = "?";
            }
            else
            {
                TestIDtxt.Text = TestID.ToString();
            }
            


            return true;









        }
    }
}
