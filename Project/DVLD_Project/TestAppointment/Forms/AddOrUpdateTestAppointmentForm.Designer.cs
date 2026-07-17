namespace DVLD_Project.TestAppointment.Forms
{
    partial class AddOrUpdateTestAppointmentForm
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
            this.addorUpdateTestAppointmentControl1 = new DVLD_Project.TestAppointment.Controls.AddorUpdateTestAppointmentControl();
            this.SuspendLayout();
            // 
            // addorUpdateTestAppointmentControl1
            // 
            this.addorUpdateTestAppointmentControl1.BackColor = System.Drawing.Color.White;
            this.addorUpdateTestAppointmentControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addorUpdateTestAppointmentControl1.Location = new System.Drawing.Point(0, 0);
            this.addorUpdateTestAppointmentControl1.Name = "addorUpdateTestAppointmentControl1";
            this.addorUpdateTestAppointmentControl1.Size = new System.Drawing.Size(800, 834);
            this.addorUpdateTestAppointmentControl1.TabIndex = 0;
            this.addorUpdateTestAppointmentControl1.TestTypeID = Business_Layer.clsTestType.enTestType.VisionTest;
            // 
            // AddOrUpdateTestAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 834);
            this.Controls.Add(this.addorUpdateTestAppointmentControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddOrUpdateTestAppointmentForm";
            this.Text = "Schedule Test Appointment ";
            this.Load += new System.EventHandler(this.AddOrUpdateTestAppointmentForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.AddorUpdateTestAppointmentControl addorUpdateTestAppointmentControl1;
    }
}