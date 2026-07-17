namespace DVLD_Project.Driver.Forms
{
    partial class DriverLicenseinfoForm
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
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.driverLicenseinfoControl = new DVLD_Project.Driver.controls.DriverLicenseinfoControl();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(316, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(386, 52);
            this.label1.TabIndex = 1;
            this.label1.Text = "Driver License Info";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::DVLD_Project.Properties.Resources.license__2_;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(351, 12);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(300, 162);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 2;
            this.guna2PictureBox1.TabStop = false;
            // 
            // driverLicenseinfoControl
            // 
            this.driverLicenseinfoControl.BackColor = System.Drawing.Color.White;
            this.driverLicenseinfoControl.Location = new System.Drawing.Point(3, 261);
            this.driverLicenseinfoControl.Name = "driverLicenseinfoControl";
            this.driverLicenseinfoControl.Size = new System.Drawing.Size(1185, 560);
            this.driverLicenseinfoControl.TabIndex = 0;
            // 
            // DriverLicenseinfoForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1190, 876);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.driverLicenseinfoControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DriverLicenseinfoForm";
            this.Text = "Driver License info";
            this.Load += new System.EventHandler(this.DriverLicenseinfoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.DriverLicenseinfoControl driverLicenseinfoControl;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}