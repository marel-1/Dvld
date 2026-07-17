using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Driver.Forms
{
    public partial class DriverLicenseinfoForm : Form
    {
      private  int _LicenseID;
        public DriverLicenseinfoForm(int LicenseID)
        {
            InitializeComponent();
            _LicenseID= LicenseID;
        }

        private void DriverLicenseinfoForm_Load(object sender, EventArgs e)
        {
            if (!driverLicenseinfoControl.LoadData(_LicenseID))
            {
                this.Close();
            }
        }
    }
}
