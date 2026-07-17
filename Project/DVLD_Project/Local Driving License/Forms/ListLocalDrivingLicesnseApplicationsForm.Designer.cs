namespace DVLD_Project.Local_Driving_License.Forms
{
    partial class ListLocalDrivingLicesnseApplicationsForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListLocalDrivingLicesnseApplicationsForm));
            this.label1 = new System.Windows.Forms.Label();
            this.Datagridview = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ScheduleTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleVisionTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicesnseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonLicesnseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRecords = new System.Windows.Forms.Label();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.AddLocalDrivingApplicationButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.TextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Datagridview)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(457, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(495, 36);
            this.label1.TabIndex = 5;
            this.label1.Text = "Local Driving Licesnse Applications ";
            // 
            // Datagridview
            // 
            this.Datagridview.AllowUserToAddRows = false;
            this.Datagridview.AllowUserToDeleteRows = false;
            this.Datagridview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Datagridview.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Datagridview.BackgroundColor = System.Drawing.Color.White;
            this.Datagridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Datagridview.ContextMenuStrip = this.contextMenuStrip1;
            this.Datagridview.Location = new System.Drawing.Point(12, 388);
            this.Datagridview.MultiSelect = false;
            this.Datagridview.Name = "Datagridview";
            this.Datagridview.ReadOnly = true;
            this.Datagridview.RowHeadersWidth = 51;
            this.Datagridview.RowTemplate.Height = 24;
            this.Datagridview.Size = new System.Drawing.Size(1488, 320);
            this.Datagridview.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.showInfoToolStripMenuItem,
            this.ScheduleTestToolStripMenuItem,
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem,
            this.showLicesnseToolStripMenuItem,
            this.showPersonLicesnseHistoryToolStripMenuItem,
            this.cancelToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(303, 212);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Enabled = false;
            this.editToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.notes_edit_modify_icon_143729;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // showInfoToolStripMenuItem
            // 
            this.showInfoToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.search_file;
            this.showInfoToolStripMenuItem.Name = "showInfoToolStripMenuItem";
            this.showInfoToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.showInfoToolStripMenuItem.Text = "Show Details";
            this.showInfoToolStripMenuItem.Click += new System.EventHandler(this.showInfoToolStripMenuItem_Click);
            // 
            // ScheduleTestToolStripMenuItem
            // 
            this.ScheduleTestToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scheduleVisionTestToolStripMenuItem,
            this.scheduleWrittenTestToolStripMenuItem,
            this.scheduleStreetTestToolStripMenuItem});
            this.ScheduleTestToolStripMenuItem.Enabled = false;
            this.ScheduleTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.examination;
            this.ScheduleTestToolStripMenuItem.Name = "ScheduleTestToolStripMenuItem";
            this.ScheduleTestToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.ScheduleTestToolStripMenuItem.Text = "Schedule Test";
            // 
            // scheduleVisionTestToolStripMenuItem
            // 
            this.scheduleVisionTestToolStripMenuItem.Enabled = false;
            this.scheduleVisionTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.eye_scanner;
            this.scheduleVisionTestToolStripMenuItem.Name = "scheduleVisionTestToolStripMenuItem";
            this.scheduleVisionTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleVisionTestToolStripMenuItem.Text = "Schedule Vision Test";
            this.scheduleVisionTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleVisionTestToolStripMenuItem_Click);
            // 
            // scheduleWrittenTestToolStripMenuItem
            // 
            this.scheduleWrittenTestToolStripMenuItem.Enabled = false;
            this.scheduleWrittenTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.studying;
            this.scheduleWrittenTestToolStripMenuItem.Name = "scheduleWrittenTestToolStripMenuItem";
            this.scheduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            this.scheduleWrittenTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleWrittenTestToolStripMenuItem_Click);
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            this.scheduleStreetTestToolStripMenuItem.Enabled = false;
            this.scheduleStreetTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.project_status_8161959;
            this.scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            this.scheduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            this.scheduleStreetTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleStreetTestToolStripMenuItem_Click);
            // 
            // issueDrivingLicesnseFirstTimeToolStripMenuItem
            // 
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Enabled = false;
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.driver_license__1_;
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Name = "issueDrivingLicesnseFirstTimeToolStripMenuItem";
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Text = "Issue Driving Licesnse (First Time)";
            this.issueDrivingLicesnseFirstTimeToolStripMenuItem.Click += new System.EventHandler(this.issueDrivingLicesnseFirstTimeToolStripMenuItem_Click);
            // 
            // showLicesnseToolStripMenuItem
            // 
            this.showLicesnseToolStripMenuItem.Enabled = false;
            this.showLicesnseToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.license__1_;
            this.showLicesnseToolStripMenuItem.Name = "showLicesnseToolStripMenuItem";
            this.showLicesnseToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.showLicesnseToolStripMenuItem.Text = "Show Licesnse";
            this.showLicesnseToolStripMenuItem.Click += new System.EventHandler(this.showLicesnseToolStripMenuItem_Click);
            // 
            // showPersonLicesnseHistoryToolStripMenuItem
            // 
            this.showPersonLicesnseHistoryToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.license__3_;
            this.showPersonLicesnseHistoryToolStripMenuItem.Name = "showPersonLicesnseHistoryToolStripMenuItem";
            this.showPersonLicesnseHistoryToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.showPersonLicesnseHistoryToolStripMenuItem.Text = "Show Person Licesnse History";
            this.showPersonLicesnseHistoryToolStripMenuItem.Click += new System.EventHandler(this.showPersonLicesnseHistoryToolStripMenuItem_Click);
            // 
            // cancelToolStripMenuItem
            // 
            this.cancelToolStripMenuItem.Enabled = false;
            this.cancelToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.icons8_cancel_48;
            this.cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            this.cancelToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.cancelToolStripMenuItem.Text = "Cancel";
            this.cancelToolStripMenuItem.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Enabled = false;
            this.deleteToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.delete__1_;
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(302, 26);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 758);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 22);
            this.label2.TabIndex = 17;
            this.label2.Text = "# Records:";
            // 
            // txtLocalRecords
            // 
            this.txtRecords.AutoSize = true;
            this.txtRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecords.Location = new System.Drawing.Point(128, 760);
            this.txtRecords.Name = "txtLocalRecords";
            this.txtRecords.Size = new System.Drawing.Size(18, 20);
            this.txtRecords.TabIndex = 18;
            this.txtRecords.Text = "0";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Black;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(50, 302);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(72, 31);
            this.guna2HtmlLabel1.TabIndex = 19;
            this.guna2HtmlLabel1.Text = "Filter by:";
            // 
            // ComboBox
            // 
            this.ComboBox.AllowDrop = true;
            this.ComboBox.BackColor = System.Drawing.SystemColors.Control;
            this.ComboBox.BorderColor = System.Drawing.Color.LightGray;
            this.ComboBox.BorderRadius = 12;
            this.ComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ComboBox.ForeColor = System.Drawing.Color.Black;
            this.ComboBox.ItemHeight = 30;
            this.ComboBox.Items.AddRange(new object[] {
            "L.D.LAppID",
            "Driving Class",
            "National No",
            "Full Name",
            "Application Date",
            "Status",
            "Passed Tests"});
            this.ComboBox.ItemsAppearance.BackColor = System.Drawing.Color.White;
            this.ComboBox.ItemsAppearance.ForeColor = System.Drawing.Color.Black;
            this.ComboBox.ItemsAppearance.SelectedBackColor = System.Drawing.Color.RoyalBlue;
            this.ComboBox.ItemsAppearance.SelectedForeColor = System.Drawing.Color.White;
            this.ComboBox.Location = new System.Drawing.Point(132, 302);
            this.ComboBox.Name = "ComboBox";
            this.ComboBox.Size = new System.Drawing.Size(254, 36);
            this.ComboBox.StartIndex = 0;
            this.ComboBox.TabIndex = 20;
            this.ComboBox.SelectedIndexChanged += new System.EventHandler(this.ComboBox_SelectedIndexChanged);
            // 
            // AddLocalDrivingApplicationButton
            // 
            this.AddLocalDrivingApplicationButton.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddLocalDrivingApplicationButton.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddLocalDrivingApplicationButton.Image = global::DVLD_Project.Properties.Resources.icons8_add_list_50;
            this.AddLocalDrivingApplicationButton.ImageOffset = new System.Drawing.Point(0, 0);
            this.AddLocalDrivingApplicationButton.ImageRotate = 0F;
            this.AddLocalDrivingApplicationButton.Location = new System.Drawing.Point(1393, 284);
            this.AddLocalDrivingApplicationButton.Name = "AddLocalDrivingApplicationButton";
            this.AddLocalDrivingApplicationButton.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddLocalDrivingApplicationButton.Size = new System.Drawing.Size(107, 98);
            this.AddLocalDrivingApplicationButton.TabIndex = 22;
            this.AddLocalDrivingApplicationButton.Click += new System.EventHandler(this.AddLocalDrivingApplicationButton_Click);
            // 
            // TextBox
            // 
            this.TextBox.BorderColor = System.Drawing.Color.LightGray;
            this.TextBox.BorderRadius = 10;
            this.TextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextBox.DefaultText = "";
            this.TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBox.IconLeft = global::DVLD_Project.Properties.Resources.icons8_search_50;
            this.TextBox.Location = new System.Drawing.Point(405, 302);
            this.TextBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextBox.Name = "TextBox";
            this.TextBox.PasswordChar = '\0';
            this.TextBox.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.TextBox.PlaceholderText = "       Search   ";
            this.TextBox.SelectedText = "";
            this.TextBox.Size = new System.Drawing.Size(172, 50);
            this.TextBox.TabIndex = 21;
            this.TextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(564, 12);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(217, 161);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 4;
            this.guna2PictureBox1.TabStop = false;
            // 
            // ListLocalDrivingLicesnseApplicationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1558, 848);
            this.Controls.Add(this.AddLocalDrivingApplicationButton);
            this.Controls.Add(this.TextBox);
            this.Controls.Add(this.ComboBox);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.txtRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Datagridview);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.guna2PictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListLocalDrivingLicesnseApplicationsForm";
            this.Text = "Local Driving Licesnse Applications ";
            ((System.ComponentModel.ISupportInitialize)(this.Datagridview)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView Datagridview;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label txtRecords;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2ComboBox ComboBox;
        private Guna.UI2.WinForms.Guna2TextBox TextBox;
        private Guna.UI2.WinForms.Guna2ImageButton AddLocalDrivingApplicationButton;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ScheduleTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleVisionTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleWrittenTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issueDrivingLicesnseFirstTimeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicesnseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonLicesnseHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
    }
}