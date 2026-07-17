using Business_Layer;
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

namespace DVLD_Project.Driver.controls
{
    public partial class DriverLicensesControl : System.Windows.Forms. UserControl
    {
        public DriverLicensesControl()
        {
            InitializeComponent();
        }

        private int _DriverID;
        DataTable LocalDT;
        DataTable InternationlDT;
        clsDriver _Driver;
        public void FillDriverLicensesGrid()
        {
            LocalDT = clsLicense.GetALlLicensesByDriverID(_DriverID);
            Datagridview.DataSource = LocalDT;
            InternationlDT = clsInternationalLicenses.GetDriverInternationalLicenses(_DriverID);
            InternationdataGridView.DataSource = InternationlDT;
            IRecordstxt.Text= InternationdataGridView.Rows.Count.ToString();
            txtLocalRecords.Text = Datagridview.Rows.Count.ToString();
        }

        public void LoadDataByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindDriverbyPersonID(PersonID);
            if(_Driver == null)
            {
                MessageBox.Show(
    "The selected person is not associated with any driver record. Please link this person to a driver first.",
    "No Driver Linked",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
                return;
            }
            _DriverID= _Driver.DriverID;

            FillDriverLicensesGrid();
        }
        public void LoadDataByDriverID(int DriverID)
        {
           _Driver = clsDriver.FindDriverbyDriverID(DriverID);
            if (_Driver == null)
            {
                MessageBox.Show(
           $"No driver was found with Driver ID: {DriverID}.",
           "Driver Not Found",
           MessageBoxButtons.OK,
           MessageBoxIcon.Warning);
                return;
            }
            _DriverID= DriverID;
            FillDriverLicensesGrid();
        }
        public void Clear()
        {
            Datagridview.DataSource = null;
           
        }
    }
}
