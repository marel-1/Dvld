using Business_Layer;
using DVLD_Project.Global;
using DVLD_Project.InternationalLicenses.forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.InternationalLicenses.From
{
    public partial class NewInternationalLicensesForm : Form
    {
        public NewInternationalLicensesForm()
        {
            InitializeComponent();
        }
        private int _LicenseID=-1;
        private int _InternationalLicenseID=-1;


        private void licenseinfoWithFilterControl1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;
            IssueButton.Enabled = false;
            if (_LicenseID == -1)
               return;

          if(licenseinfoWithFilterControl1.SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (clsInternationalLicenses.HasActiveInternationalLicense(licenseinfoWithFilterControl1.SelectedLicenseInfo.DriverID))
            {
                MessageBox.Show("Person already have an active international license  " ,"Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   return;

            }
            IssueButton.Enabled = true;


        }

        private void NewInternationalLicensesForm_Load(object sender, EventArgs e)
        {
            ApplicationDatetxt.Text = DateTime.Now.ToString();
            IssueDatetxt.Text = ApplicationDatetxt.Text;
            ExpirationDatetxt.Text = DateTime.Now.AddYears(1).ToString();
            Feestxt.Text =  ((float) clsApplicationtype.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees).ToString()+ "$";
            Usertxt.Text=clsGlobal.CurrentUser.UserName;
        }

        private void IssueButton_Click(object sender, EventArgs e)
        {
            if (licenseinfoWithFilterControl1.SelectedLicenseInfo == null)
            {
                MessageBox.Show(
       "Please select a valid license.",
       "Invalid Selection",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);
                return;
            }
            clsInternationalLicenses InternationalLicense = new clsInternationalLicenses();
             InternationalLicense.ApplicantPersonID = licenseinfoWithFilterControl1.SelectedLicenseInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.PaidFees =(float) clsApplicationtype.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;


            InternationalLicense.DriverID = licenseinfoWithFilterControl1.SelectedLicenseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = licenseinfoWithFilterControl1.SelectedLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);

            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            InternationalLicense.IsActive = true;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            lApplicationIDtxt.Text = InternationalLicense.ApplicationID.ToString();
            LLicenseIDtxt.Text = InternationalLicense.InternationalLicenseID.ToString();
            _InternationalLicenseID = InternationalLicense.InternationalLicenseID;
            MessageBox.Show
                ("International License Issued Successfully with ID=" + 
                InternationalLicense.InternationalLicenseID.ToString(), 
                "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            licenseinfoWithFilterControl1.FilterEnabled = false;
            IssueButton.Enabled = false;
            showInternationalLicenseInfolabe.Enabled = true;



        }

        private void showInternationalLicenseInfolabe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InternationalLicenseInfoForm form = new InternationalLicenseInfoForm(_InternationalLicenseID);
            form.ShowDialog();
        }
    }











}
