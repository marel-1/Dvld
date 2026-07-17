using Business_Layer;
using DVLD_Project.Properties;
using DVLD_Project.Tests.Forms;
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
    public partial class ListTestAppointmentsForm : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
         private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        public ListTestAppointmentsForm(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
           _LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            _TestTypeID= TestTypeID;
        }
        private void _UpdateTestTypeLabelAndImage()
        {
            switch (_TestTypeID)
            {

                case clsTestType.enTestType.VisionTest:
                    {
                        Testtypetxt.Text = "Vision Test";
                        TestTypeImage.Image = Resources.eye_test; break;
                    }
                case clsTestType.enTestType.WrittenTest:
                    {
                        Testtypetxt.Text = "Written Test";
                        TestTypeImage.Image = Resources.write; break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        Testtypetxt.Text = "Street Test";
                        TestTypeImage.Image = Resources.driving_school; break;
                    }
            }




        }
        private void _LoadTestAppointmentsByApplicationAndTestType()
        {
            dataGridView1.DataSource = clsTestAppointment.
                GetTestAppointmentsByApplicationAndTestType(_LocalDrivingLicenseApplicationID, _TestTypeID);
               







    }

        
        private void _CountRecords()
        {
            txtRecords.Text = dataGridView1.RowCount.ToString();
        }
        

        private void ListTestAppointmentsForm_Load(object sender, EventArgs e)
        {
            _LoadTestAppointmentsByApplicationAndTestType();
            _CountRecords();
            _UpdateTestTypeLabelAndImage();
            drivingLicenseApplcationInfo1.LoadDatabyLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
        }

        private void AddNewAppoinetButton_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication
                .FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
          if(LocalDrivingLicenseApplication.IsThereanActiveTestAppointment(_TestTypeID))
            {
                MessageBox.Show("Person Already have an active appointment for this test," +
                    " You cannot add new appointment", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            clsTest LastTest = LocalDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID);
            if (LastTest == null)
            {
                _ShowAddOrUpdateTestAppointmentForm(-1);
                return;
            }
            if (LastTest.TestResult == true)
            {

                MessageBox.Show("This person already passed this " +
                    "test before, you can only retake faild test", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            _ShowAddOrUpdateTestAppointmentForm(-1);



        }


       private void _ShowAddOrUpdateTestAppointmentForm(int TestAppointmentID)
        {
            AddOrUpdateTestAppointmentForm form = new AddOrUpdateTestAppointmentForm(TestAppointmentID,_TestTypeID,
                  _LocalDrivingLicenseApplicationID);
            form.Size = new Size(700, 900);
            form.ShowDialog();
            _LoadTestAppointmentsByApplicationAndTestType();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID= (int)dataGridView1.CurrentRow.Cells[0].Value;
            _ShowAddOrUpdateTestAppointmentForm(TestAppointmentID);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            TakeTest form = new TakeTest(TestAppointmentID, _TestTypeID);
            form.Size = new Size(500, 780);
                form.ShowDialog();
            _LoadTestAppointmentsByApplicationAndTestType();

        }
    }
}
