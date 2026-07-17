namespace DVLD_Project.Users.Forms
{
    partial class ChangeUserPasswordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeUserPasswordForm));
            this.userInfoControl = new DVLD_Project.Users.controls.UserInfoControl();
            this.label3 = new System.Windows.Forms.Label();
            this.TextCurrentPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TextNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TextConfirmPassowrd = new Guna.UI2.WinForms.Guna2TextBox();
            this.SaveButton = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // userInfoControl
            // 
            this.userInfoControl.Location = new System.Drawing.Point(1, 1);
            this.userInfoControl.Name = "userInfoControl";
            this.userInfoControl.Size = new System.Drawing.Size(1419, 610);
            this.userInfoControl.TabIndex = 0;
            this.userInfoControl.Load += new System.EventHandler(this.userInfoControl_Load);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 625);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 22);
            this.label3.TabIndex = 32;
            this.label3.Text = "Current Password:";
            // 
            // TextCurrentPassword
            // 
            this.TextCurrentPassword.BorderColor = System.Drawing.Color.LightGray;
            this.TextCurrentPassword.BorderRadius = 10;
            this.TextCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextCurrentPassword.DefaultText = "";
            this.TextCurrentPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextCurrentPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextCurrentPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextCurrentPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextCurrentPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextCurrentPassword.ForeColor = System.Drawing.Color.Black;
            this.TextCurrentPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextCurrentPassword.Location = new System.Drawing.Point(251, 625);
            this.TextCurrentPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextCurrentPassword.Name = "TextCurrentPassword";
            this.TextCurrentPassword.PasswordChar = '\0';
            this.TextCurrentPassword.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextCurrentPassword.PlaceholderText = "";
            this.TextCurrentPassword.SelectedText = "";
            this.TextCurrentPassword.Size = new System.Drawing.Size(184, 34);
            this.TextCurrentPassword.TabIndex = 35;
            this.TextCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TextCurrentPassword_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 665);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 22);
            this.label1.TabIndex = 36;
            this.label1.Text = "New Password:";
            // 
            // TextNewPassword
            // 
            this.TextNewPassword.BorderColor = System.Drawing.Color.LightGray;
            this.TextNewPassword.BorderRadius = 10;
            this.TextNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextNewPassword.DefaultText = "";
            this.TextNewPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextNewPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextNewPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextNewPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextNewPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextNewPassword.ForeColor = System.Drawing.Color.Black;
            this.TextNewPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextNewPassword.Location = new System.Drawing.Point(251, 665);
            this.TextNewPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextNewPassword.Name = "TextNewPassword";
            this.TextNewPassword.PasswordChar = '\0';
            this.TextNewPassword.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextNewPassword.PlaceholderText = "";
            this.TextNewPassword.SelectedText = "";
            this.TextNewPassword.Size = new System.Drawing.Size(184, 34);
            this.TextNewPassword.TabIndex = 38;
            this.TextNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TextNewPassword_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 714);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 22);
            this.label2.TabIndex = 39;
            this.label2.Text = "Confirm Password:";
            // 
            // TextConfirmPassowrd
            // 
            this.TextConfirmPassowrd.BorderColor = System.Drawing.Color.LightGray;
            this.TextConfirmPassowrd.BorderRadius = 10;
            this.TextConfirmPassowrd.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextConfirmPassowrd.DefaultText = "";
            this.TextConfirmPassowrd.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextConfirmPassowrd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextConfirmPassowrd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextConfirmPassowrd.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextConfirmPassowrd.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextConfirmPassowrd.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextConfirmPassowrd.ForeColor = System.Drawing.Color.Black;
            this.TextConfirmPassowrd.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextConfirmPassowrd.Location = new System.Drawing.Point(251, 709);
            this.TextConfirmPassowrd.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextConfirmPassowrd.Name = "TextConfirmPassowrd";
            this.TextConfirmPassowrd.PasswordChar = '\0';
            this.TextConfirmPassowrd.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextConfirmPassowrd.PlaceholderText = "";
            this.TextConfirmPassowrd.SelectedText = "";
            this.TextConfirmPassowrd.Size = new System.Drawing.Size(184, 34);
            this.TextConfirmPassowrd.TabIndex = 41;
            this.TextConfirmPassowrd.Validating += new System.ComponentModel.CancelEventHandler(this.TextConfirmPassowrd_Validating);
            // 
            // SaveButton
            // 
            this.SaveButton.Animated = true;
            this.SaveButton.BackColor = System.Drawing.Color.Transparent;
            this.SaveButton.BorderRadius = 12;
            this.SaveButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SaveButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SaveButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SaveButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SaveButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(128)))), ((int)(((byte)(235)))));
            this.SaveButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Image = global::DVLD_Project.Properties.Resources.diskette;
            this.SaveButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.SaveButton.Location = new System.Drawing.Point(680, 750);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(108)))), ((int)(((byte)(215)))));
            this.SaveButton.ShadowDecoration.Color = System.Drawing.Color.Gray;
            this.SaveButton.ShadowDecoration.Depth = 5;
            this.SaveButton.ShadowDecoration.Enabled = true;
            this.SaveButton.Size = new System.Drawing.Size(141, 40);
            this.SaveButton.TabIndex = 50;
            this.SaveButton.Text = "     Save";
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.SystemColors.Control;
            this.guna2PictureBox2.Image = global::DVLD_Project.Properties.Resources.eye;
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(205, 707);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 40;
            this.guna2PictureBox2.TabStop = false;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.SystemColors.Control;
            this.guna2PictureBox1.Image = global::DVLD_Project.Properties.Resources.password_cracking;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(205, 665);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 37;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2PictureBox3
            // 
            this.guna2PictureBox3.BackColor = System.Drawing.SystemColors.Control;
            this.guna2PictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox3.Image")));
            this.guna2PictureBox3.ImageRotate = 0F;
            this.guna2PictureBox3.Location = new System.Drawing.Point(205, 623);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox3.TabIndex = 34;
            this.guna2PictureBox3.TabStop = false;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ChangeUserPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1536, 802);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.TextConfirmPassowrd);
            this.Controls.Add(this.guna2PictureBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TextNewPassword);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextCurrentPassword);
            this.Controls.Add(this.guna2PictureBox3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.userInfoControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChangeUserPasswordForm";
            this.Text = "Change  Password";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.UserInfoControl userInfoControl;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox3;
        private Guna.UI2.WinForms.Guna2TextBox TextCurrentPassword;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox TextNewPassword;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2TextBox TextConfirmPassowrd;
        private Guna.UI2.WinForms.Guna2Button SaveButton;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}