namespace DVLD_Project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DrivingLicensesServicestoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reNewDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.replaceForLostOrDamagedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reTakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MangeApplicationstoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loaclDrivingLicenseApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicensesToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mangeDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mangeApplicationTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MangeTestTypesStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.pepoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DriversToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.accountSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ApplicationsToolStripMenuItem,
            this.pepoleToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.DriversToolStripMenuItem1,
            this.accountSettingsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1860, 54);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ApplicationsToolStripMenuItem
            // 
            this.ApplicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DrivingLicensesServicestoolStripMenuItem,
            this.MangeApplicationstoolStripMenuItem,
            this.detainLicensesToolStripMenuItem4,
            this.mangeApplicationTypeToolStripMenuItem,
            this.MangeTestTypesStripMenuItem5});
            this.ApplicationsToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.application;
            this.ApplicationsToolStripMenuItem.Name = "ApplicationsToolStripMenuItem";
            this.ApplicationsToolStripMenuItem.Size = new System.Drawing.Size(138, 50);
            this.ApplicationsToolStripMenuItem.Text = "Applications";
            // 
            // DrivingLicensesServicestoolStripMenuItem
            // 
            this.DrivingLicensesServicestoolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicenseToolStripMenuItem,
            this.reNewDrivingLicenseToolStripMenuItem,
            this.replaceForLostOrDamagedLicenseToolStripMenuItem,
            this.reTakeTestToolStripMenuItem});
            this.DrivingLicensesServicestoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("DrivingLicensesServicestoolStripMenuItem.Image")));
            this.DrivingLicensesServicestoolStripMenuItem.Name = "DrivingLicensesServicestoolStripMenuItem";
            this.DrivingLicensesServicestoolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.DrivingLicensesServicestoolStripMenuItem.Text = "Driving Licenses Services";
            // 
            // newDrivingLicenseToolStripMenuItem
            // 
            this.newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseToolStripMenuItem,
            this.internationalLicenseToolStripMenuItem});
            this.newDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("newDrivingLicenseToolStripMenuItem.Image")));
            this.newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
            this.newDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(343, 26);
            this.newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
            // 
            // localLicenseToolStripMenuItem
            // 
            this.localLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("localLicenseToolStripMenuItem.Image")));
            this.localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
            this.localLicenseToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            this.localLicenseToolStripMenuItem.Text = "Local License";
            this.localLicenseToolStripMenuItem.Click += new System.EventHandler(this.localLicenseToolStripMenuItem_Click);
            // 
            // internationalLicenseToolStripMenuItem
            // 
            this.internationalLicenseToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.icons8_international_license_50;
            this.internationalLicenseToolStripMenuItem.Name = "internationalLicenseToolStripMenuItem";
            this.internationalLicenseToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            this.internationalLicenseToolStripMenuItem.Text = "International License";
            this.internationalLicenseToolStripMenuItem.Click += new System.EventHandler(this.internationalLicenseToolStripMenuItem_Click);
            // 
            // reNewDrivingLicenseToolStripMenuItem
            // 
            this.reNewDrivingLicenseToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.transport_16494195;
            this.reNewDrivingLicenseToolStripMenuItem.Name = "reNewDrivingLicenseToolStripMenuItem";
            this.reNewDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(343, 26);
            this.reNewDrivingLicenseToolStripMenuItem.Text = "ReNew Driving License";
            this.reNewDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.reNewDrivingLicenseToolStripMenuItem_Click);
            // 
            // replaceForLostOrDamagedLicenseToolStripMenuItem
            // 
            this.replaceForLostOrDamagedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("replaceForLostOrDamagedLicenseToolStripMenuItem.Image")));
            this.replaceForLostOrDamagedLicenseToolStripMenuItem.Name = "replaceForLostOrDamagedLicenseToolStripMenuItem";
            this.replaceForLostOrDamagedLicenseToolStripMenuItem.Size = new System.Drawing.Size(343, 26);
            this.replaceForLostOrDamagedLicenseToolStripMenuItem.Text = "Replace For Lost Or Damaged License";
            this.replaceForLostOrDamagedLicenseToolStripMenuItem.Click += new System.EventHandler(this.replaceForLostOrDamagedLicenseToolStripMenuItem_Click);
            // 
            // reTakeTestToolStripMenuItem
            // 
            this.reTakeTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.exam__1_;
            this.reTakeTestToolStripMenuItem.Name = "reTakeTestToolStripMenuItem";
            this.reTakeTestToolStripMenuItem.Size = new System.Drawing.Size(343, 26);
            this.reTakeTestToolStripMenuItem.Text = "ReTake Test";
            this.reTakeTestToolStripMenuItem.Click += new System.EventHandler(this.reTakeTestToolStripMenuItem_Click);
            // 
            // MangeApplicationstoolStripMenuItem
            // 
            this.MangeApplicationstoolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loaclDrivingLicenseApplicationToolStripMenuItem});
            this.MangeApplicationstoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("MangeApplicationstoolStripMenuItem.Image")));
            this.MangeApplicationstoolStripMenuItem.Name = "MangeApplicationstoolStripMenuItem";
            this.MangeApplicationstoolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.MangeApplicationstoolStripMenuItem.Text = "Mange Applications";
            // 
            // loaclDrivingLicenseApplicationToolStripMenuItem
            // 
            this.loaclDrivingLicenseApplicationToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.driver_license;
            this.loaclDrivingLicenseApplicationToolStripMenuItem.Name = "loaclDrivingLicenseApplicationToolStripMenuItem";
            this.loaclDrivingLicenseApplicationToolStripMenuItem.Size = new System.Drawing.Size(312, 26);
            this.loaclDrivingLicenseApplicationToolStripMenuItem.Text = "Loacl Driving License Application";
            this.loaclDrivingLicenseApplicationToolStripMenuItem.Click += new System.EventHandler(this.loaclDrivingLicenseApplicationToolStripMenuItem_Click);
            // 
            // detainLicensesToolStripMenuItem4
            // 
            this.detainLicensesToolStripMenuItem4.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.detainLicenseToolStripMenuItem,
            this.releaseDetainedLicenseToolStripMenuItem,
            this.mangeDetainedLicenseToolStripMenuItem});
            this.detainLicensesToolStripMenuItem4.Image = global::DVLD_Project.Properties.Resources.padlock;
            this.detainLicensesToolStripMenuItem4.Name = "detainLicensesToolStripMenuItem4";
            this.detainLicensesToolStripMenuItem4.Size = new System.Drawing.Size(255, 26);
            this.detainLicensesToolStripMenuItem4.Text = "Detain Licenses";
            // 
            // detainLicenseToolStripMenuItem
            // 
            this.detainLicenseToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.padlock1;
            this.detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
            this.detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.detainLicenseToolStripMenuItem.Text = "DetainLicense";
            this.detainLicenseToolStripMenuItem.Click += new System.EventHandler(this.detainLicenseToolStripMenuItem_Click);
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            this.releaseDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releaseDetainedLicenseToolStripMenuItem.Image")));
            this.releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            this.releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            this.releaseDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedLicenseToolStripMenuItem_Click);
            // 
            // mangeDetainedLicenseToolStripMenuItem
            // 
            this.mangeDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("mangeDetainedLicenseToolStripMenuItem.Image")));
            this.mangeDetainedLicenseToolStripMenuItem.Name = "mangeDetainedLicenseToolStripMenuItem";
            this.mangeDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.mangeDetainedLicenseToolStripMenuItem.Text = "Mange Detained License";
            this.mangeDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.mangeDetainedLicenseToolStripMenuItem_Click);
            // 
            // mangeApplicationTypeToolStripMenuItem
            // 
            this.mangeApplicationTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("mangeApplicationTypeToolStripMenuItem.Image")));
            this.mangeApplicationTypeToolStripMenuItem.Name = "mangeApplicationTypeToolStripMenuItem";
            this.mangeApplicationTypeToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.mangeApplicationTypeToolStripMenuItem.Text = "Mange Application Type";
            this.mangeApplicationTypeToolStripMenuItem.Click += new System.EventHandler(this.mangeApplicationTypeToolStripMenuItem_Click);
            // 
            // MangeTestTypesStripMenuItem5
            // 
            this.MangeTestTypesStripMenuItem5.Image = ((System.Drawing.Image)(resources.GetObject("MangeTestTypesStripMenuItem5.Image")));
            this.MangeTestTypesStripMenuItem5.Name = "MangeTestTypesStripMenuItem5";
            this.MangeTestTypesStripMenuItem5.Size = new System.Drawing.Size(255, 26);
            this.MangeTestTypesStripMenuItem5.Text = "Mange Test Types";
            this.MangeTestTypesStripMenuItem5.Click += new System.EventHandler(this.MangeTestTypesStripMenuItem5_Click);
            // 
            // pepoleToolStripMenuItem
            // 
            this.pepoleToolStripMenuItem.AutoSize = false;
            this.pepoleToolStripMenuItem.BackColor = System.Drawing.SystemColors.Control;
            this.pepoleToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pepoleToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("pepoleToolStripMenuItem.Image")));
            this.pepoleToolStripMenuItem.Name = "pepoleToolStripMenuItem";
            this.pepoleToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.pepoleToolStripMenuItem.Size = new System.Drawing.Size(180, 50);
            this.pepoleToolStripMenuItem.Text = "Pepole";
            this.pepoleToolStripMenuItem.Click += new System.EventHandler(this.pepoleToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usersToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.icons8_users_94;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(116, 50);
            this.usersToolStripMenuItem.Text = "Users";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // DriversToolStripMenuItem1
            // 
            this.DriversToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("DriversToolStripMenuItem1.Image")));
            this.DriversToolStripMenuItem1.Name = "DriversToolStripMenuItem1";
            this.DriversToolStripMenuItem1.Size = new System.Drawing.Size(101, 50);
            this.DriversToolStripMenuItem1.Text = "Drivers";
            this.DriversToolStripMenuItem1.Click += new System.EventHandler(this.DriversToolStripMenuItem1_Click);
            // 
            // accountSettingsToolStripMenuItem
            // 
            this.accountSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.signOutToolStripMenuItem});
            this.accountSettingsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("accountSettingsToolStripMenuItem.Image")));
            this.accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            this.accountSettingsToolStripMenuItem.Size = new System.Drawing.Size(166, 50);
            this.accountSettingsToolStripMenuItem.Text = "Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.user__1_;
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(207, 26);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.reset_password;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(207, 26);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.logout;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(207, 26);
            this.signOutToolStripMenuItem.Text = "Sign Out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1860, 727);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "DVLD";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pepoleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DriversToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem accountSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DrivingLicensesServicestoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MangeApplicationstoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicensesToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem mangeApplicationTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MangeTestTypesStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem loaclDrivingLicenseApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reNewDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem replaceForLostOrDamagedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mangeDetainedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reTakeTestToolStripMenuItem;
    }
}

