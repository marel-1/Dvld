using Business_Layer;
using DVLD_Project.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Local_Driving_License.Forms
{
    public partial class AddorUpdateLocalDrivingLicenseApplicationform : Form
    {
       private enum Mode { AddNew = 0, Update = 1 };
        private Mode _Mode;
        private int _LocalDrivingLicenseApplicationID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
           
        public AddorUpdateLocalDrivingLicenseApplicationform(int ID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = ID;
        }
        private void _FullComboBox()
        {
            DataTable Countries = Business_Layer.clsLicenseClass.GetLicenseClasses();
            foreach (DataRow Row in Countries.Rows)
            {
                ComboBox.Items.Add(Row["ClassName"]);
            }
            ComboBox.SelectedIndex = 0;
        }
        private void _ChangeIDlabel()
        {
            IDtxt.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
        }
        private void _ChangeCreatedBylabel(string Username)
        {
            Usertxt.Text = Username;
        }
        private void _ChangeDateLabel(string Date)
        {
            Datetxt.Text= Date;
        }
        private void _ChangeFormNameandTitle()
        {
            if (_Mode ==Mode.AddNew)
            {
                this.Text = "New Local Driving License Application";
                Title.Text = "New Local Driving License Application";
            }
            else if (_Mode ==Mode.Update)
            {
                this.Text = "Update Local Driving License Application";
                Title.Text = "Update Local Driving License Application";
            }
        }
        private void _LoadData()
        {

            _FullComboBox();
            if (_LocalDrivingLicenseApplicationID == -1)
            {
                _Mode= Mode.AddNew;
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                _ChangeCreatedBylabel(clsGlobal.CurrentUser.UserName);
                _ChangeDateLabel(DateTime.Now.ToString("dd/MM/yyyy"));


            }
            else
            {
                _Mode = Mode.Update;

                _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.
                   FindByLocalDrivingLicenseApplicationID
                    (_LocalDrivingLicenseApplicationID);
                if (_LocalDrivingLicenseApplication == null)
                {

                    MessageBox.Show(
        "Local Driving License Application was not found.",
        "Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
                    this.Close();
                    return;




                }

                _ChangeIDlabel();
                _ChangeDateLabel( _LocalDrivingLicenseApplication.ApplicationDate.ToString());
                ComboBox.SelectedIndex = ComboBox.FindString(_LocalDrivingLicenseApplication.
                    LicenseClassInfo.ClassName);
                _ChangeCreatedBylabel(_LocalDrivingLicenseApplication.CreatedByUserInfo.UserName);
                personInfoWithFilter.LoadPersonInfo(this,_LocalDrivingLicenseApplication.ApplicantPersonID);
                _DisableFilter();



            }

            _ChangeFormNameandTitle();






        }
        private void _DisableFilter()
        {
            personInfoWithFilter.FilterEnabled = false;
        }
        private void NextButton_Click(object sender, EventArgs e)
        {
         if(personInfoWithFilter.personNotSet())
            {
                MessageBox.Show("Please choose a person before continuing.",
      "Missing Information",
      MessageBoxButtons.OK,
      MessageBoxIcon.Warning);
                return; 

            }

            tabControl.SelectedIndex = 1;
                }

        private void SaveButton_Click(object sender, EventArgs e)
        {


            if (personInfoWithFilter.personNotSet())
            {
                MessageBox.Show("Please choose a person before continuing.",
      "Missing Information",
      MessageBoxButtons.OK,
      MessageBoxIcon.Warning);
                return;

            }
          
            int LicenseClassID=   (clsLicenseClass.Find(@ComboBox.Text.Trim())).LicenseClassID;
            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(
                personInfoWithFilter.PersonID, (int)clsApplication.enApplicationType.NewDrivingLicense, LicenseClassID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, " +
                    "the selected Person Already have an active application for the selected class with ID=" 
                    + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ComboBox.Focus();
                return;
            }


            if (clsLicense.IsLicenseExistByPersonID(personInfoWithFilter.PersonID, LicenseClassID))
            {
                MessageBox.Show(
                    "This person already has a license for this class.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }













            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.LastStatusDate=DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicantPersonID = personInfoWithFilter.PersonID;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;//new
            _LocalDrivingLicenseApplication.PaidFees = 15;
            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;

            if (_LocalDrivingLicenseApplication.Save())
            {
                MessageBox.Show(
                    "Data saved successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                _Mode = Mode.Update;
                _ChangeFormNameandTitle();
                _ChangeIDlabel();
                _ChangeCreatedBylabel(_LocalDrivingLicenseApplication.CreatedByUserInfo.UserName);
                _ChangeDateLabel(DateTime.Now.ToString("dd/MM/yyyy"));
                _DisableFilter();





            }
            else
            {
                MessageBox.Show(
                    "Failed to save data.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }




        }

        private void AddorUpdateLocalDrivingLicenseApplicationform_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

      
    }
}
