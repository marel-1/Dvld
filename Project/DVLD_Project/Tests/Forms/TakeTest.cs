using Business_Layer;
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

namespace DVLD_Project.Tests.Forms
{
    public partial class TakeTest : Form
    {
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID ;
        private int TestID;
        private clsTest _Test=new clsTest();
        private clsTestType.enTestType _TestTypeID;
        public TakeTest(int TestAppointmentID, clsTestType.enTestType testTypeID)
        {
            InitializeComponent();
           
            _TestTypeID = testTypeID;
            _TestAppointmentID = TestAppointmentID;

        }
        private bool _IsTestResultNotSelected()
        {
            return (RBPass.Checked == false && RBFail.Checked == false);
        }

        private void TakeTest_Load(object sender, EventArgs e)
        {
          if( ! secheduledTestControl1.LoadData(_TestAppointmentID, _TestTypeID))
            {
                SaveButton.Enabled = false;
                return;
            }
            if (secheduledTestControl1.TestID != -1)
            {
                SaveButton.Visible = false;
                SaveButton.Enabled = false;
                _Test = clsTest.FindTestByTestID(secheduledTestControl1.TestID);
                if (_Test != null)
                {
                    Notestxt.Text = _Test.Notes;
                    if (_Test.TestResult == true)
                    {
                        RBPass.Checked = true;
                    }
                    else
                    {
                        RBFail.Checked = true;
                    }
                }

            }
            else
            {
                _Test = new clsTest();
            }





        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (_IsTestResultNotSelected())
            {
                MessageBox.Show(
       "Please select a test result before continuing.",
       "Test Result Required",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.",
                     "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No
            )
            {
                return;
            }
            _Test.Notes = Notestxt.Text.Trim();
            _Test.TestAppointmentID= _TestAppointmentID;
            _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if (RBPass.Checked)
            {
                _Test.TestResult = true;
            }else if (RBFail.Checked)
            {
                _Test.TestResult = false;
            }
            if (_Test.Save())
            {

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
