namespace DVLD_Project.Users.Forms
{
    partial class UserInfoForm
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
            this.userInfoControl = new DVLD_Project.Users.controls.UserInfoControl();
            this.SuspendLayout();
            // 
            // userInfoControl
            // 
            this.userInfoControl.Location = new System.Drawing.Point(12, -12);
            this.userInfoControl.Name = "userInfoControl";
            this.userInfoControl.Size = new System.Drawing.Size(1213, 848);
            this.userInfoControl.TabIndex = 0;
            // 
            // UserInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 744);
            this.Controls.Add(this.userInfoControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserInfoForm";
            this.Text = "User Info";
            this.Load += new System.EventHandler(this.UserInfoForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.UserInfoControl userInfoControl;
    }
}