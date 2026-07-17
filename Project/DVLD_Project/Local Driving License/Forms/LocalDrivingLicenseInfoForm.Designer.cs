namespace DVLD_Project.Local_Driving_License.Forms
{
    partial class LocalDrivingLicenseInfoForm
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
            this.drivingLicenseApplcationInfo1 = new DVLD_Project.Local_Driving_License.controls.DrivingLicenseApplcationInfo();
            this.SuspendLayout();
            // 
            // drivingLicenseApplcationInfo1
            // 
            this.drivingLicenseApplcationInfo1.Location = new System.Drawing.Point(-1, 12);
            this.drivingLicenseApplcationInfo1.Name = "drivingLicenseApplcationInfo1";
            this.drivingLicenseApplcationInfo1.Size = new System.Drawing.Size(1128, 800);
            this.drivingLicenseApplcationInfo1.TabIndex = 0;
            this.drivingLicenseApplcationInfo1.Load += new System.EventHandler(this.drivingLicenseApplcationInfo1_Load);
            // 
            // LocalDrivingLicenseInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 758);
            this.Controls.Add(this.drivingLicenseApplcationInfo1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LocalDrivingLicenseInfoForm";
            this.Text = "Local Driving License Info";
            this.ResumeLayout(false);

        }

        #endregion

        private controls.DrivingLicenseApplcationInfo drivingLicenseApplcationInfo1;
    }
}