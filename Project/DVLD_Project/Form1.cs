using DVLD_Project.Application.Forms;
using DVLD_Project.DetainedLicense;
using DVLD_Project.Driver.Forms;
using DVLD_Project.Global;
using DVLD_Project.InternationalLicenses.From;
using DVLD_Project.License.Forms;
using DVLD_Project.Local_Driving_License.Forms;
using DVLD_Project.TestTypes.Forms;
using DVLD_Project.Users.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DVLD_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        bool _closeMainMenu = true;

      
        public delegate void MenuActionHandler();

        
        public event MenuActionHandler RequestCloseMenu;
        public event MenuActionHandler RequestShowMenu;


        private void pepoleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PepoleListForm pepoleList = new PepoleListForm();
            pepoleList.Size = new Size(1380, 630);
            pepoleList.Show();
           


        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListUsers userform = new ListUsers();
            userform.Size= new Size(1380, 630);
            userform.StartPosition = FormStartPosition.CenterScreen;

            userform.ShowDialog();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(_closeMainMenu)
            RequestCloseMenu.Invoke();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfoForm form = new UserInfoForm(clsGlobal.CurrentUser.UserID);
               
        
            form.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeUserPasswordForm form = new ChangeUserPasswordForm(clsGlobal.CurrentUser.UserID);


        
            form.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _closeMainMenu = false;
            clsGlobal.CurrentUser = null;
            RequestShowMenu.Invoke();
            this.Close();

        }

        private void mangeApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MangeApplicationtypesform form = new MangeApplicationtypesform();
            form.ShowDialog();
        }

        private void MangeTestTypesStripMenuItem5_Click(object sender, EventArgs e)
        {
            MangeTestTypesForm form = new MangeTestTypesForm();
            form.ShowDialog();
        }

        private void loaclDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListLocalDrivingLicesnseApplicationsForm form = new ListLocalDrivingLicesnseApplicationsForm();
            form.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddorUpdateLocalDrivingLicenseApplicationform form = new AddorUpdateLocalDrivingLicenseApplicationform(-1);
            form.Size = new Size(1111, 810);
            form.ShowDialog();
        }

        private void DriversToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ListDrivers form = new ListDrivers();
                form.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewInternationalLicensesForm form = new NewInternationalLicensesForm();

            form.Size = new Size(700, 1900);
            form.AutoScroll = true;
            form.ShowDialog();
        }

        private void reNewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReNewLocalDrivingLicenseForm form = new ReNewLocalDrivingLicenseForm();
            form.ShowDialog();
        }

        private void replaceForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReplaceLostOrDamagedLicenseForm form = new ReplaceLostOrDamagedLicenseForm();
            
            form.Size = new Size(1305, 790);
            form.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetainLicenseForm form = new DetainLicenseForm();
            form.Size = new Size(1305, 790);
            form.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm form = new ReleaseDetainedLicenseForm();
            form.Size = new Size(1305, 790);
            form.ShowDialog();
        }

        private void mangeDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MangeDetainLicenseForm form = new MangeDetainLicenseForm();
           form.Size=new Size(1330,573);
            form.ShowDialog();
        }

        private void reTakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListLocalDrivingLicesnseApplicationsForm form = new ListLocalDrivingLicesnseApplicationsForm();
            form.ShowDialog();

        }
    }
}