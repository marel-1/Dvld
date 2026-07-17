using Business_Layer;
using DVLD_Project.Driver.Forms;
using DVLD_Project.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.License.Forms
{
    public partial class ReNewLocalDrivingLicenseForm : Form
    {
        public ReNewLocalDrivingLicenseForm()
        {
            InitializeComponent();
        }
       private int _NewLicenseID = -1;

        private void licenseinfoWithFilterControl1_OnLicenseSelected(int obj)
        {
            RenewButton.Enabled = false;


            if (!licenseinfoWithFilterControl1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show(
       "The selected license is still valid and has not expired.",
       "License Status",
       MessageBoxButtons.OK,
       MessageBoxIcon.Information);
                return;
            }
            if (!licenseinfoWithFilterControl1.SelectedLicenseInfo.IsActive)
            {

                MessageBox.Show(
       "The selected license is not active. Please choose an active license.",
       "Inactive License",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);
                return;

            }
            ExpirationDatetxt.Text = DateTime.Now.AddYears(licenseinfoWithFilterControl1.SelectedLicenseInfo.
                licenseClassInfo.DefaultValidityLenght).ToShortDateString();
            LicenseFesstxt.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.licenseClassInfo.PaidFees.ToString();
            TotalFesstxt.Text = (Single.Parse(LicenseFesstxt.Text) + Single.Parse(ApplicationFeestxt.Text)).ToString();
            Notestxt.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.Notes;
            RenewButton.Enabled = true;
        }

        private void ReNewLocalDrivingLicenseForm_Load(object sender, EventArgs e)
        {
            ApplicationFeestxt.Text = ((float)(clsApplicationtype.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees)).ToString();
            ApplicationDatetxt.Text = DateTime.Now.ToShortDateString();
            IssueDatetxt.Text = DateTime.Now.ToShortDateString();
            Usertxt.Text = clsGlobal.CurrentUser.UserName;
           

        }

        private void RenewButton_Click(object sender, EventArgs e)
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
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = licenseinfoWithFilterControl1.SelectedLicenseInfo.ReNewLicense(clsGlobal
                .CurrentUser.UserID, Notestxt.Text.Trim());
            if (NewLicense != null)
            {
                RLApplicationIDtxt.Text= NewLicense.ApplicationID.ToString();
                ReNewLicenseIDtxt.Text = NewLicense.LicenseID.ToString();
                _NewLicenseID= NewLicense.LicenseID;
                RenewButton.Enabled = false;
                licenseinfoWithFilterControl1.FilterEnabled = false;
                showNewLicenseInfolabe.Enabled = true;

                MessageBox.Show("Licensed Renewed Successfully with ID=" + 
                    _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }

            MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void showNewLicenseInfolabe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(_NewLicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();

        }
    }
}