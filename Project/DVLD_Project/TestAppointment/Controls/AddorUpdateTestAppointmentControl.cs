using Business_Layer;
using DVLD_Project.Global;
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

namespace DVLD_Project.TestAppointment.Controls
{
    public partial class AddorUpdateTestAppointmentControl : UserControl
    {
      private float _TotalFees = 0;
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode = enMode.AddNew;

        public enum enCreationMode {FirstTimeSchedule=0 , RetakeTestSchedule= 1}
        private enCreationMode _CreationMode=enCreationMode.FirstTimeSchedule;
        private clsTestType.enTestType _TestTypeID=clsTestType.enTestType.VisionTest;
        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;
                _UpdateTestTypeLabelAndImage();


            }
        }









        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID=-1;
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID=-1;
      public AddorUpdateTestAppointmentControl()
        {
            InitializeComponent();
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
        private bool _LoadTestAppointmentdata()
        {
            _TestAppointment = clsTestAppointment.FindTestAppointment(_TestAppointmentID);
            if( _TestAppointment == null)
            {
                MessageBox.Show(
    "Test appointment not found.",
    "Error",
    MessageBoxButtons.OK,
    MessageBoxIcon.Error);
                SaveButton.Enabled = false;
                return false;
            }
            if(DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
            {
                TPDate.MinDate=DateTime.Now;
            }
            else
            {
                TPDate.MinDate = _TestAppointment.AppointmentDate;

            }

            Feestxt.Tag= _TestAppointment.PaidFees;
            Feestxt.Text = Feestxt.Tag.ToString();
            TPDate.Value = _TestAppointment.AppointmentDate;
            if (_TestAppointment.RetakeTestApplicationID == -1)
            {

                Title.Text = "Schedule Test";
                RAppFesstxt.Text = "0$";
                RAppFesstxt.Tag = 0;

                ReTakeTestinfobox.Enabled = false;
            }
            else
            {
                RIDtxt.Text= _TestAppointment.RetakeTestApplicationID.ToString();
                ReTakeTestinfobox.Enabled = true;
                float RAppFess = _TestAppointment.RetakeTestAppInfo.PaidFees;
                RAppFesstxt.Text = RAppFess.ToString() + '$';
                RAppFesstxt.Tag = RAppFess;
                Title.Text = "Schedule Retake Test";

            }
            return true;


        }

private bool _HandleActiveTestAppointmentConstrain()
        {
            if(_Mode==enMode.AddNew  && _LocalDrivingLicenseApplication.IsThereanActiveTestAppointment(_TestTypeID))
            {
                MessageBox.Show(
       "There is already an active test appointment for this test. You cannot create another appointment until the current one is completed or canceled.",
       "Active Appointment Exists",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);

                SaveButton.Enabled = false;

                return false;
            }
            return true;
        }
        private bool _HandleAppoinmentLockedConstrain()
        {
            if (_TestAppointment.IsLocked)
            {
                MessageBox.Show(
       "This test appointment is locked and cannot be modified.",
       "Locked Appointment",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);

                SaveButton.Enabled = false;
                return false;
            }
            return true;
        }


        public void LoadData(int localDrivingLicenseApplicationID,int AppointmentID=-1)
        {
            TPDate.MaxDate = new DateTime(9998, 12, 31);
            if (AppointmentID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }
            _LocalDrivingLicenseApplicationID=localDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
            _TestAppointmentID=AppointmentID;
            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show(
             "No local driving license application was found.",
          "Application Not Found",
          MessageBoxButtons.OK,
                  MessageBoxIcon.Warning);
                SaveButton.Enabled = false;

                return;
            }

            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_TestTypeID))
            {
                _CreationMode = enCreationMode.RetakeTestSchedule;
              
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }
            if(_CreationMode== enCreationMode.RetakeTestSchedule)
            {
                ReTakeTestinfobox.Enabled = true;
                decimal RAppFess = clsApplicationtype.Find((int)clsApplication.enApplicationType.RetakeTest).Fees;
                RAppFesstxt.Text = RAppFess.ToString() + '$';
                RAppFesstxt.Tag = RAppFess;
                Title.Text = "Schedule Retake Test";
                
            }
            else
            {
                Title.Text = "Schedule Test";
                ReTakeTestinfobox.Enabled = false;
            }
            LocalApplactionIdtxt.Text = _LocalDrivingLicenseApplicationID.ToString();
            Classtxt.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            Nametxt.Text = _LocalDrivingLicenseApplication.PersonInfo.GetFullName();
            Trialtxt.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();
            if (_Mode == enMode.AddNew)
            {
                Feestxt.Tag = clsTestType.Find(_TestTypeID).Fees;
                Feestxt.Text = Feestxt.Tag.ToString();

                TPDate.MinDate= DateTime.Now;
                _TestAppointment = new clsTestAppointment();




            }
            else
            {
                if (!_LoadTestAppointmentdata())
                    return ;
            }
            if (!_HandleActiveTestAppointmentConstrain())
                return;
            if (!_HandleAppoinmentLockedConstrain())
                return;
            _TotalFees = Convert.ToSingle(RAppFesstxt.Tag) + Convert.ToSingle(Feestxt.Tag);
            TotalFesstxt.Text = _TotalFees.ToString();
        }
        private bool _HandelRetakeApplication()
        {
            if (_Mode == enMode.AddNew && _CreationMode==enCreationMode.RetakeTestSchedule) {
                clsApplication APP = new clsApplication();
                APP.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                APP.ApplicationDate = DateTime.Now;
                APP.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                APP.LastStatusDate= DateTime.Now;
                APP.PaidFees = Convert.ToSingle(RAppFesstxt.Tag);
                APP.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if (!APP.Save())
                {
                    MessageBox.Show(
            "Failed to save the retake test application.",
            "Save Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
                    return false;
                }
                else
                {
                    _TestAppointment.RetakeTestApplicationID = APP.ApplicationID;
                    RIDtxt.Text = APP.ApplicationID.ToString();
                    return true;
                }

            }
            return true;
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!_HandelRetakeApplication())
                return;
            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID= _LocalDrivingLicenseApplicationID;
            _TestAppointment.PaidFees = _TotalFees;
            _TestAppointment.AppointmentDate = TPDate.Value;
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if (_TestAppointment.Save())
            {
                MessageBox.Show(
       "Test Appointment saved successfully.",
       "Success",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
                _Mode = enMode.Update;

            }
            else
            {
                MessageBox.Show(
    "Failed to save the Test Appointment.",
    "Error",
    MessageBoxButtons.OK,
    MessageBoxIcon.Error);
            }

        }
    }
}
