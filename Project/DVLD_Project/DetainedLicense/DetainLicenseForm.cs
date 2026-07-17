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
    public partial class DetainLicenseForm : Form
    {
        public DetainLicenseForm()
        {
            InitializeComponent();
        }
        private int _DetainID;
        private void licenseinfoWithFilterControl1_OnLicenseSelected(int obj)
        {
            DetainButton.Enabled = false;

            if (licenseinfoWithFilterControl1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License i already detained, choose another one.", "Not allowed",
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
            DetainButton.Enabled = true;
        }
        private bool _IsNumber(string value)
        {
            return decimal.TryParse(value,out _);
        }
        private void FineFeestxt_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(FineFeestxt.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(FineFeestxt, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(FineFeestxt, null);

            }
            ;


            if (!_IsNumber(FineFeestxt.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(FineFeestxt, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(FineFeestxt, null);
            }
            

        }

        private void DetainButton_Click(object sender, EventArgs e)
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
            
            if (!ValidateChildren())
                return;
            if (MessageBox.Show("Are you sure you want to detain this license?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            _DetainID = licenseinfoWithFilterControl1.SelectedLicenseInfo.Detain(Convert.ToSingle(FineFeestxt.Text.Trim()),
                clsGlobal.CurrentUser.UserID);
            if (_DetainID == -1)
            {
                MessageBox.Show("Faild to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            DetainIDtxt.Text = _DetainID.ToString();
            MessageBox.Show("License Detained Successfully with ID=" + 
                _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            licenseinfoWithFilterControl1.FilterEnabled = false;
           DetainButton.Enabled = false;
            showLicenseInfolabe.Enabled = true;
            FineFeestxt.Enabled = false;


        }

        private void DetainLicenseForm_Load(object sender, EventArgs e)
        {
            DetainDatetxt.Text = DateTime.Now.ToShortDateString();
            Usertxt.Text = clsGlobal.CurrentUser.UserName;

        }

        private void showLicenseInfolabe_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(licenseinfoWithFilterControl1.SelectedLicenseInfo.LicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();
        }
    }
}
