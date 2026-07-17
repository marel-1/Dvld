namespace DVLD_Project
{
    partial class PersonDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PersonDetailsForm));
            this.personInfoControl = new DVLD_Project.PersonInfoControl();
            this.SuspendLayout();
            // 
            // personInfoControl
            // 
            this.personInfoControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.personInfoControl.Location = new System.Drawing.Point(0, 0);
            this.personInfoControl.Name = "personInfoControl";
            this.personInfoControl.Size = new System.Drawing.Size(1107, 527);
            this.personInfoControl.TabIndex = 0;
            // 
            // PersonDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 527);
            this.Controls.Add(this.personInfoControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PersonDetailsForm";
            this.Text = "Person Details";
            this.ResumeLayout(false);

        }

        #endregion

        private PersonInfoControl personInfoControl;
    }
}