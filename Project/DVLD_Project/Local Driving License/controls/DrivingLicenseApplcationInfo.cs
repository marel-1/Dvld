using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Local_Driving_License.controls
{
    public partial class DrivingLicenseApplcationInfo : UserControl
    {
        public DrivingLicenseApplcationInfo()
        {
            InitializeComponent();
        }
        private int _LocalDrivingLicenseApplicationID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public int LocalDrivingLicenseApplication { get {
                return
                    _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID; }
        }
        public bool LoadDatabyLocalDrivingLicenseApplicationID(int LocalDrivingLicenseApplicationID)
        {

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.
                   FindByLocalDrivingLicenseApplicationID
                   (LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {

                MessageBox.Show(
    "Local Driving License Application was not found.",
    "Error",
    MessageBoxButtons.OK,
    MessageBoxIcon.Error);
                
                return false;




            }
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;

            LocalApplactionIdtxt.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            ApplactionIdtxt.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
            Teststxt.Text = _LocalDrivingLicenseApplication.GetPassedTestCount().ToString();
            Datetxt.Text = _LocalDrivingLicenseApplication.ApplicationDate.ToString();
            Feestxt.Text= _LocalDrivingLicenseApplication.PaidFees.ToString();
            LicenseClasstxt.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            Applicanttxt.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            StatusDatetxt.Text = _LocalDrivingLicenseApplication.LastStatusDate.ToString();
            Statustxt.Text = _LocalDrivingLicenseApplication.StatusText;
            Typetxt.Text = _LocalDrivingLicenseApplication.ApplicationTypeInfo.Title;
            Usertxt.Text = _LocalDrivingLicenseApplication.CreatedByUserInfo.UserName;
            return true;





        }
        public bool LoadDatabyApplicationID(int ApplicationID)
        {

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.
                   FindByApplicationiD
                   (ApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {

                MessageBox.Show(
    "Local Driving License Application was not found.",
    "Error",
    MessageBoxButtons.OK,
    MessageBoxIcon.Error);

                return false;




            }
            _LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;

            LocalApplactionIdtxt.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            ApplactionIdtxt.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
            Teststxt.Text = _LocalDrivingLicenseApplication.GetPassedTestCount().ToString();
            Datetxt.Text = _LocalDrivingLicenseApplication.ApplicationDate.ToString();
            Feestxt.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            LicenseClasstxt.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            Applicanttxt.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            StatusDatetxt.Text = _LocalDrivingLicenseApplication.LastStatusDate.ToString();
            Statustxt.Text = _LocalDrivingLicenseApplication.StatusText;
            Typetxt.Text = _LocalDrivingLicenseApplication.ApplicationTypeInfo.Title;
            Usertxt.Text = _LocalDrivingLicenseApplication.CreatedByUserInfo.UserName;
            return true;





        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            PersonDetailsForm form = new PersonDetailsForm(_LocalDrivingLicenseApplication.ApplicantPersonID);
            form.ShowDialog();

        }
    }
}
