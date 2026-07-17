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

namespace DVLD_Project.TestAppointment.Forms
{
    public partial class AddOrUpdateTestAppointmentForm : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private int _TestAppointmentID = -1;
        public AddOrUpdateTestAppointmentForm(int TestAppointmentID,
            clsTestType.enTestType TestTypeID,int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _TestAppointmentID =TestAppointmentID;
            _LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
        }

        private void AddOrUpdateTestAppointmentForm_Load(object sender, EventArgs e)
        {
            addorUpdateTestAppointmentControl1.TestTypeID= _TestTypeID;
            addorUpdateTestAppointmentControl1.LoadData(_LocalDrivingLicenseApplicationID, _TestAppointmentID);
        }
    }
}
