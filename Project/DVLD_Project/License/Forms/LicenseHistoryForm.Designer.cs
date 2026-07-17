namespace DVLD_Project.License.Forms
{
    partial class LicenseHistoryForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.driverLicensesControl1 = new DVLD_Project.Driver.controls.DriverLicensesControl();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.personInfoWithFilter1 = new DVLD_Project.PersonInfoWithFilter();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(70, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 42);
            this.label1.TabIndex = 21;
            this.label1.Text = "Licenses History";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.driverLicensesControl1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 433);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1829, 517);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver License";
            // 
            // driverLicensesControl1
            // 
            this.driverLicensesControl1.Location = new System.Drawing.Point(7, 27);
            this.driverLicensesControl1.Margin = new System.Windows.Forms.Padding(4);
            this.driverLicensesControl1.Name = "driverLicensesControl1";
            this.driverLicensesControl1.Size = new System.Drawing.Size(1815, 510);
            this.driverLicensesControl1.TabIndex = 0;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::DVLD_Project.Properties.Resources.license__3_;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(77, 158);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(286, 201);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 24;
            this.guna2PictureBox1.TabStop = false;
            // 
            // personInfoWithFilter1
            // 
            this.personInfoWithFilter1.FilterEnabled = true;
            this.personInfoWithFilter1.Location = new System.Drawing.Point(413, 12);
            this.personInfoWithFilter1.Name = "personInfoWithFilter1";
            this.personInfoWithFilter1.ShowAddPerson = true;
            this.personInfoWithFilter1.Size = new System.Drawing.Size(1419, 425);
            this.personInfoWithFilter1.TabIndex = 22;
            this.personInfoWithFilter1.OnPersonSelected += new System.Action<int>(this.personInfoWithFilter1_OnPersonSelected);
            // 
            // LicenseHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1844, 962);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.personInfoWithFilter1);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LicenseHistoryForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "License History";
            this.Load += new System.EventHandler(this.LicenseHistoryForm_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private PersonInfoWithFilter personInfoWithFilter1;
        private System.Windows.Forms.GroupBox groupBox1;
        private Driver.controls.DriverLicensesControl driverLicensesControl1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}