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

    public partial class LicenseinfoWithFilterControl : UserControl
    {
        public event Action<int> OnLicenseSelected;
       
           

        protected virtual void PersonSelected(int LicenseID) {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }
        private int _LicenseID = -1;

        public int LicenseID
        {
            get { return driverLicenseinfoControl1.LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        { get { return driverLicenseinfoControl1.LicenseInfo; } }


        public bool FilterEnabled
        {
            set { FiltergroupBox.Enabled = value; }
            get { return FiltergroupBox.Enabled; }
        }

        public LicenseinfoWithFilterControl()
        {
            InitializeComponent();

        }
        public void LoadLicenseInfo(int LicenseID)
        {



            
            
            if (OnLicenseSelected != null && FilterEnabled&& driverLicenseinfoControl1.LoadData(LicenseID))
            {
                _LicenseID = driverLicenseinfoControl1.LicenseID;
                OnLicenseSelected(_LicenseID);
            }
               
                


        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FilterTextBox.Text))
                return;
            int.TryParse(FilterTextBox.Text, out int ID);
            LoadLicenseInfo(ID);

        }

        private void FilterTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


            
            if (e.KeyChar == (char)13)
            {

                SearchButton.PerformClick();

            }
        }
    }
}