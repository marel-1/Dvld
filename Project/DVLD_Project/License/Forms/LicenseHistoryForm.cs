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
    public partial class LicenseHistoryForm : Form
    {
        private int _PersonID = -1;
        public LicenseHistoryForm(int PersonID)
        {
            InitializeComponent();
            _PersonID=PersonID;
        }
        public LicenseHistoryForm()
        {
            InitializeComponent();
          
        }

        private void LicenseHistoryForm_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                personInfoWithFilter1.LoadPersonInfo(this, _PersonID);
                personInfoWithFilter1.FilterEnabled = false;
                


            }
        }

        private void personInfoWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
            {
                driverLicensesControl1.Clear();
            }
            else
            {
                driverLicensesControl1.LoadDataByPersonID(_PersonID);
            }
        }
    }
}
