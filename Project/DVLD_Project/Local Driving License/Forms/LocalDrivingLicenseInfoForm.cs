using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Local_Driving_License.Forms
{
    public partial class LocalDrivingLicenseInfoForm : Form
    {
        private int _ID;
        public LocalDrivingLicenseInfoForm(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void drivingLicenseApplcationInfo1_Load(object sender, EventArgs e)
        {
           if(drivingLicenseApplcationInfo1.LoadDatabyLocalDrivingLicenseApplicationID(_ID) == false)
            {
                this.Close();
                return;
            }
        }
    }
}
