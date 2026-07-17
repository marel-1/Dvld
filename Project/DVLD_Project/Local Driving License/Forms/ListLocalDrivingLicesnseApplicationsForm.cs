using Business_Layer;
using DVLD_Project.Driver.Forms;
using DVLD_Project.License.Forms;
using DVLD_Project.TestAppointment.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Business_Layer.clsTestType;

namespace DVLD_Project.Local_Driving_License.Forms
{
    public partial class ListLocalDrivingLicesnseApplicationsForm : Form
    {
       private DataTable DT;
        private DataView DV;
        public ListLocalDrivingLicesnseApplicationsForm()
        {
            InitializeComponent();
            _LoadData();
        }
      private  void _LoadData()
        {
            DT = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplication();
            Datagridview.DataSource = DT;
            txtRecords.Text = Datagridview.Rows.Count.ToString();


        }

        private void ApplyFilter(string SearchText)
        {
            string f = "";
            DV = new DataView(DT);







            if (SearchText != "")
            {





                f = "CONVERT([" + ComboBox.SelectedItem.ToString() + "], 'System.String') LIKE '%" + SearchText + "%'";



                DV.RowFilter = f;
                Datagridview.DataSource = DV;
            }

            else
            {
                if(DV.Count!=0)
                DV.Sort = ComboBox.SelectedItem.ToString() + " ASC";
                Datagridview.DataSource = DV;
            }
        }
        private void _RefreshData()
        {
            _LoadData();
            TextBox.Text = "";
            ComboBox.SelectedIndex = 0;
            ApplyFilter(TextBox.Text);

        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter(TextBox.Text.Trim());
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(TextBox.Text.Trim());
        }

        private void AddLocalDrivingApplicationButton_Click(object sender, EventArgs e)
        {
            AddorUpdateLocalDrivingLicenseApplicationform form = new AddorUpdateLocalDrivingLicenseApplicationform(-1);
          form.Size = new Size(1111, 810);
            form.ShowDialog();
            _RefreshData();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddorUpdateLocalDrivingLicenseApplicationform form = new AddorUpdateLocalDrivingLicenseApplicationform(
                (int)Datagridview
                .CurrentRow.
                Cells["L.D.LAppID"].Value);
            form.Size = new Size(1111, 810);
            form.ShowDialog();
            _RefreshData();
        }

        private void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseInfoForm form = new LocalDrivingLicenseInfoForm((int)Datagridview
                .CurrentRow.
                Cells["L.D.LAppID"].Value);
            form.ShowDialog();
            _RefreshData();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

            int LocalDrivingLicenseApplicationID = (int)Datagridview
                .CurrentRow.
                Cells["L.D.LAppID"].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.
                FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);
            int totalPassedTests= (int)Datagridview
                .CurrentRow.
                Cells[6].Value;
            bool LicenseExists = clsLicense.IsLicenseExistByPersonID(LocalDrivingLicenseApplication.ApplicantPersonID, 
                LocalDrivingLicenseApplication.LicenseClassID);

            showPersonLicesnseHistoryToolStripMenuItem.Enabled = LicenseExists;
             issueDrivingLicesnseFirstTimeToolStripMenuItem.Enabled = !LicenseExists&&(totalPassedTests==3);
             ScheduleTestToolStripMenuItem.Enabled = !LicenseExists && LocalDrivingLicenseApplication.ApplicationStatus == clsLocalDrivingLicenseApplication.enApplicationStatus.New; ;
             showLicesnseToolStripMenuItem.Enabled = LicenseExists;
            editToolStripMenuItem.Enabled = !LicenseExists &&
                LocalDrivingLicenseApplication.ApplicationStatus == clsLocalDrivingLicenseApplication.enApplicationStatus.New;
            cancelToolStripMenuItem.Enabled = LocalDrivingLicenseApplication.ApplicationStatus == clsLocalDrivingLicenseApplication.enApplicationStatus.New;
            deleteToolStripMenuItem.Enabled = LocalDrivingLicenseApplication.ApplicationStatus == clsLocalDrivingLicenseApplication.enApplicationStatus.New;


            if (ScheduleTestToolStripMenuItem.Enabled) {


                bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
                bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
                bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);
                scheduleVisionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;
                scheduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;

            }











        }

        private void _OpenListTestAppointmentsForm( clsTestType.enTestType TestType)
        {
            int LocalDrivingLicenseApplicationID = (int)Datagridview.CurrentRow.Cells[0].Value;
            ListTestAppointmentsForm form = new ListTestAppointmentsForm(LocalDrivingLicenseApplicationID, TestType);
            form.Size = new Size(956, 810);
            form.AutoScroll = true;
            form.ShowDialog();
            _RefreshData();
        }
               
        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            _OpenListTestAppointmentsForm(clsTestType.enTestType.VisionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenListTestAppointmentsForm(clsTestType.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenListTestAppointmentsForm(clsTestType.enTestType.StreetTest);
        }

        private void issueDrivingLicesnseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)Datagridview.CurrentRow.Cells[0].Value;
            IssueLicenseForm form = new IssueLicenseForm(LocalDrivingLicenseApplicationID);
            form.Size = new Size(900, 825);
            form.ShowDialog();
            _RefreshData();
        }

        private void showLicesnseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(
                (int)Datagridview.CurrentRow.Cells[0].Value).GetActiveLicenseID();
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(LicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();
            _RefreshData();
        }

        private void showPersonLicesnseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = 
                clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(
                   (int)Datagridview.CurrentRow.Cells[0].Value);

            LicenseHistoryForm form = new LicenseHistoryForm(localDrivingLicenseApplication.ApplicantPersonID);
            form.Size = new Size(1400, 1009);
            form.ShowDialog();
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.
                FindByLocalDrivingLicenseApplicationID((int)Datagridview.CurrentRow.Cells[0].Value);
            if (MessageBox.Show(
          "Are you sure you want to cancel this application?",
          "Confirm Cancellation",
          MessageBoxButtons.YesNo,
          MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsApplication.CancelApplication(localDrivingLicenseApplication.ApplicationID))
                {
                    MessageBox.Show(
                        "Application has been cancelled successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Failed to cancel the application.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                _RefreshData();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)Datagridview.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshData();
                }
                else
                {
                    MessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        }
}
