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

namespace DVLD_Project.DetainedLicense
{
    public partial class ReleaseDetainedLicenseForm : Form
    {
        private int _SelectedLicenseID = -1;
        public ReleaseDetainedLicenseForm()
        {
            InitializeComponent();
            _LoadApplicationFee();
        }
        public ReleaseDetainedLicenseForm(int LicenseID)
        {
            InitializeComponent();
            _LoadApplicationFee();
            _SelectedLicenseID = LicenseID;
            licenseinfoWithFilterControl1.LoadLicenseInfo(_SelectedLicenseID);
            licenseinfoWithFilterControl1.FilterEnabled = false;
        }
        private void _LoadApplicationFee()
        {
            ApplicationFeestxt.Text = (((float)clsApplicationtype.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees)).ToString();

        }

        private void licenseinfoWithFilterControl1_OnLicenseSelected(int obj)
        {
            ReleaseButton.Enabled = false;
            if (!licenseinfoWithFilterControl1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License is Not detained, choose another one.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LicenseIDtxt.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.LicenseID.ToString();
            DetainDatetxt.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.DetainedLicenseInfo.DetainDate.ToShortDateString();
            DetainIDtxt.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.DetainedLicenseInfo.DetainID.ToString();
             FineFesstxtx.Text = licenseinfoWithFilterControl1.SelectedLicenseInfo.DetainedLicenseInfo.FineFees.ToString();
            Usertxt.Text = clsGlobal.CurrentUser.UserName;
            TotalFesstxt.Text = (Convert.ToSingle(ApplicationFeestxt.Text) + Convert.ToSingle(FineFesstxtx.Text)).ToString();
            ReleaseButton.Enabled = true;
        }

        private void ReleaseButton_Click(object sender, EventArgs e)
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
            if (MessageBox.Show("Are you sure you want to release this detained  " +
                "license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;


            bool IsReleased = licenseinfoWithFilterControl1.SelectedLicenseInfo.
                ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);
            if (IsReleased)
            {
                ApplicationIDtxt.Text = ApplicationID.ToString();

                licenseinfoWithFilterControl1.FilterEnabled = false;
                ReleaseButton.Enabled = false;
                showLicenseInfolabe.Enabled = true;
                MessageBox.Show("Detained License" +
                    " released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;






            }
            MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);





        }

        private void showLicenseInfolabe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(licenseinfoWithFilterControl1.SelectedLicenseInfo.LicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();
        }
    }
}
