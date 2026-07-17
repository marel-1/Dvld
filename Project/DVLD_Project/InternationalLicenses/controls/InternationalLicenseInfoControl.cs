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

namespace DVLD_Project.InternationalLicenses.controls
{
    public partial class InternationalLicenseInfoControl : UserControl
    {
        private int _InternationalLicenseID;
        public int InternationalLicenseID { get { return _InternationalLicenseID; } }
        clsInternationalLicenses _InternationalLicense;
        public InternationalLicenseInfoControl()
        {
            InitializeComponent();
        }
        public bool LoadData(int internationalLicenseID)
        {
            _InternationalLicenseID = internationalLicenseID;
            _InternationalLicense = clsInternationalLicenses.FindInternationalLicenseByinternationalLicenseID(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show(
        "International License not found.",
        "Not Found",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    );
                return false;
            }

            Nametxt.Text = _InternationalLicense.ApplicantFullName;
            IntLicenseIDtxt.Text = _InternationalLicenseID.ToString();
            LicenseIDtxt.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            NationalNotxt.Text = _InternationalLicense.PersonInfo.Nationalno.ToString();
            Gendrotxt.Text = (_InternationalLicense.PersonInfo.Gendor == 0)
    ? "Male"
    : "Female";
            IssueDatetxt.Text = _InternationalLicense.IssueDate.ToString();
            ApplicationIDtxt.Text = _InternationalLicense.ApplicationID.ToString();
            IsActivetxt.Text = (_InternationalLicense.IsActive == true) ? "Yes" : "No";
            DOBtxt.Text = _InternationalLicense.PersonInfo.DateOfBirth.ToString();
            DriverIDtxt.Text = _InternationalLicense.DriverID.ToString();
            ExpirationDatetxt.Text = _InternationalLicense.ExpirationDate.ToString();
            return true;

        }
    }
}
