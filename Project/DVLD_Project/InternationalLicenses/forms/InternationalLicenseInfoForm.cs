using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.InternationalLicenses.forms
{
    public partial class InternationalLicenseInfoForm : Form
    {
        private int _InternationalLicenseID;
        public InternationalLicenseInfoForm(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;
        }

        private void InternationalLicenseInfoForm_Load(object sender, EventArgs e)
        {
            if (!internationalLicenseInfoControl1.LoadData(_InternationalLicenseID))
            {
                this.Close();
                return;
            }
        }
    }
}
