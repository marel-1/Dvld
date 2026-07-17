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
using System.Web.UI;
using System.Windows.Forms;
using static Business_Layer.clsLicense;

namespace DVLD_Project.License.Forms
{
    public partial class ReplaceLostOrDamagedLicenseForm : Form
    {
        public ReplaceLostOrDamagedLicenseForm()
        {
            InitializeComponent();
        }
        private int _NewLicenseID = -1;
        private int _GetApplicationTypeID()
        {
            if (RDamaged.Checked)
            {
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
            }
            else
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
        }
        
        private enIssueReason _GetIssueReason()
        {

            if (RDamaged.Checked)
            {
                return enIssueReason.DamagedReplacement;
            }else 
                return enIssueReason.LostReplacement;
            }

        private void ReplaceLostOrDamagedLicenseForm_Load(object sender, EventArgs e)
        {
            ApplicationDatetxt.Text = DateTime.Now.ToShortDateString();
            Usertxt.Text = clsGlobal.CurrentUser.UserName;
            RDamaged.Checked = true;
        }
        private void _UpdateLabels(string title)
        {
            Title.Text = title;
            this.Text = Title.Text;
            ApplicationFeestxt.Text = ((float)(clsApplicationtype.Find(_GetApplicationTypeID()).Fees)).ToString();
        }
        private void RDamaged_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateLabels("Replacement for Damaged License");
           

        }

        private void RLost_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateLabels("Replacement for Lost License");

        }

        private void licenseinfoWithFilterControl1_OnLicenseSelected(int obj)
        {
            ReplaceButton.Enabled = false;
          if (!licenseinfoWithFilterControl1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;

            }
            ReplaceButton.Enabled = true;

        }

        private void ReplaceButton_Click(object sender, EventArgs e)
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
            if (MessageBox.Show("Are you sure you want to Issue a Replacement for the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsLicense NewLicense = licenseinfoWithFilterControl1.SelectedLicenseInfo.
                Replace(_GetIssueReason(), clsGlobal.CurrentUser.UserID, _GetApplicationTypeID());
            if (NewLicense == null)
            {

                MessageBox.Show("Faild to Issue a replacemnet for this  License", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }
            _NewLicenseID = NewLicense.LicenseID;
            ReplacedLicenseIDtxt.Text = _NewLicenseID.ToString();
            LRApplicationIDtxt.Text = NewLicense.ApplicationID.ToString();
            ReplaceButton.Enabled = false;
            licenseinfoWithFilterControl1.FilterEnabled = false;
            gbReplacementFor.Enabled = false;
            showNewLicenseInfolabe.Enabled = true;
            MessageBox.Show("Licensed Replaced Successfully with ID=" + 
                _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);







        }

        private void showNewLicenseInfolabe_Click(object sender, EventArgs e)
        {
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(_NewLicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();
        }
    }
    }
