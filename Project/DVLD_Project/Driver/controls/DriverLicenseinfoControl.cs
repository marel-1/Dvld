using Business_Layer;
using DVLD_Project.Properties;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace DVLD_Project.Driver.controls
{
    public partial class DriverLicenseinfoControl : UserControl
    {
        private int _LicenseID;
       private clsLicense _License;
        public int  LicenseID { get { return _LicenseID; } }
        public
         clsLicense   LicenseInfo
        {  get { return _License; } }
        public DriverLicenseinfoControl()
        {
            InitializeComponent();
            
        }
        private void _LoadPersonImage()
        {
            

            string ImagePath = _License.DriverInfo.PersonInfo.Image;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pictureBox1.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        public bool LoadData(int licenseID)
        {
            _LicenseID = licenseID;
            _License = clsLicense.Find(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show(
       "License not found.",
       "Error",
       MessageBoxButtons.OK,
       MessageBoxIcon.Error);

                return false;
            }
            classtxt.Text = _License.licenseClassInfo.ClassName;
            Nametxt.Text = _License.DriverInfo.PersonInfo.GetFullName();
            LicenseIDtxt.Text = _License.LicenseID.ToString();
            NationalNotxt.Text = _License.DriverInfo.PersonInfo.Nationalno;
            Gendrotxt.Text = (_License.DriverInfo.PersonInfo.Gendor == 0) ? "Male" : "Female";
            IssueDatetxt.Text = _License.IssueDate.ToString();
            Reasontxt.Text = _License.IssueReasonText;
            Notestxt.Text = _License.Notes;
            IsActivetxt.Text = (_License.IsActive) ? "Yes" : "No";
           IsDetainedtxt.Text=(_License.IsDetained) ? "Yes" : "No";
            DriverIDtxt.Text = _License.DriverID.ToString();
            DOBtxt.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString();
            ExpirationDatetxt.Text= _License.ExpirationDate.ToString();
            _LoadPersonImage();
            return true;





        }
    }
}
