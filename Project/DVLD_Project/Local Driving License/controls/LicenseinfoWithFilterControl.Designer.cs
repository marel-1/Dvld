namespace DVLD_Project.Local_Driving_License.controls
{
    partial class LicenseinfoWithFilterControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.driverLicenseinfoControl1 = new DVLD_Project.Driver.controls.DriverLicenseinfoControl();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.FiltergroupBox = new System.Windows.Forms.GroupBox();
            this.SearchButton = new Guna.UI2.WinForms.Guna2Button();
            this.FilterTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2GroupBox1.SuspendLayout();
            this.FiltergroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // driverLicenseinfoControl1
            // 
            this.driverLicenseinfoControl1.BackColor = System.Drawing.Color.White;
            this.driverLicenseinfoControl1.Location = new System.Drawing.Point(3, 44);
            this.driverLicenseinfoControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.driverLicenseinfoControl1.Name = "driverLicenseinfoControl1";
            this.driverLicenseinfoControl1.Size = new System.Drawing.Size(1359, 715);
            this.driverLicenseinfoControl1.TabIndex = 0;
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Controls.Add(this.driverLicenseinfoControl1);
            this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.guna2GroupBox1.Location = new System.Drawing.Point(3, 134);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1365, 739);
            this.guna2GroupBox1.TabIndex = 1;
            this.guna2GroupBox1.Text = "Driver License Info";
            // 
            // FiltergroupBox
            // 
            this.FiltergroupBox.Controls.Add(this.SearchButton);
            this.FiltergroupBox.Controls.Add(this.FilterTextBox);
            this.FiltergroupBox.Controls.Add(this.label1);
            this.FiltergroupBox.Location = new System.Drawing.Point(6, 28);
            this.FiltergroupBox.Name = "FiltergroupBox";
            this.FiltergroupBox.Size = new System.Drawing.Size(519, 100);
            this.FiltergroupBox.TabIndex = 2;
            this.FiltergroupBox.TabStop = false;
            this.FiltergroupBox.Text = "Filter";
            // 
            // SearchButton
            // 
            this.SearchButton.BorderRadius = 15;
            this.SearchButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SearchButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SearchButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SearchButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SearchButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.SearchButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.ForeColor = System.Drawing.Color.White;
            this.SearchButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.SearchButton.Image = global::DVLD_Project.Properties.Resources.icons8_search_50;
            this.SearchButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.SearchButton.Location = new System.Drawing.Point(365, 39);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.SearchButton.Size = new System.Drawing.Size(138, 33);
            this.SearchButton.TabIndex = 17;
            this.SearchButton.Text = "Search";
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // FilterTextBox
            // 
            this.FilterTextBox.BorderColor = System.Drawing.Color.LightGray;
            this.FilterTextBox.BorderRadius = 10;
            this.FilterTextBox.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.FilterTextBox.DefaultText = "";
            this.FilterTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.FilterTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.FilterTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.FilterTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.FilterTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FilterTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterTextBox.Location = new System.Drawing.Point(131, 39);
            this.FilterTextBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.FilterTextBox.Name = "FilterTextBox";
            this.FilterTextBox.PasswordChar = '\0';
            this.FilterTextBox.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.FilterTextBox.PlaceholderText = "   ";
            this.FilterTextBox.SelectedText = "";
            this.FilterTextBox.Size = new System.Drawing.Size(208, 25);
            this.FilterTextBox.TabIndex = 16;
            this.FilterTextBox.UseWaitCursor = true;
            this.FilterTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FilterTextBox_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "LicenseID:";
            // 
            // LicenseinfoWithFilterControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.FiltergroupBox);
            this.Controls.Add(this.guna2GroupBox1);
            this.Name = "LicenseinfoWithFilterControl";
            this.Size = new System.Drawing.Size(1371, 876);
            this.guna2GroupBox1.ResumeLayout(false);
            this.FiltergroupBox.ResumeLayout(false);
            this.FiltergroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Driver.controls.DriverLicenseinfoControl driverLicenseinfoControl1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.GroupBox FiltergroupBox;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox FilterTextBox;
        private Guna.UI2.WinForms.Guna2Button SearchButton;
    }
}
