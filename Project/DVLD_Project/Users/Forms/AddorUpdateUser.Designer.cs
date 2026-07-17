namespace DVLD_Project.Users.Forms
{
    partial class AddorUpdateUserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddorUpdateUserForm));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.PersonainfoPage = new System.Windows.Forms.TabPage();
            this.personInfoWithFilter = new DVLD_Project.PersonInfoWithFilter();
            this.NextButton = new Guna.UI2.WinForms.Guna2Button();
            this.LoginInfoPage = new System.Windows.Forms.TabPage();
            this.SaveButton = new Guna.UI2.WinForms.Guna2Button();
            this.chIsActive = new System.Windows.Forms.CheckBox();
            this.guna2PictureBox4 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.TextconfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.TextPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TextUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.UserIDtxt = new System.Windows.Forms.Label();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl.SuspendLayout();
            this.PersonainfoPage.SuspendLayout();
            this.LoginInfoPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.PersonainfoPage);
            this.tabControl.Controls.Add(this.LoginInfoPage);
            this.tabControl.Location = new System.Drawing.Point(13, 84);
            this.tabControl.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1313, 658);
            this.tabControl.TabIndex = 0;
            this.tabControl.TabStop = false;
            // 
            // PersonainfoPage
            // 
            this.PersonainfoPage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.PersonainfoPage.Controls.Add(this.personInfoWithFilter);
            this.PersonainfoPage.Controls.Add(this.NextButton);
            this.PersonainfoPage.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.PersonainfoPage.Location = new System.Drawing.Point(4, 29);
            this.PersonainfoPage.Margin = new System.Windows.Forms.Padding(4);
            this.PersonainfoPage.Name = "PersonainfoPage";
            this.PersonainfoPage.Size = new System.Drawing.Size(1305, 625);
            this.PersonainfoPage.TabIndex = 0;
            this.PersonainfoPage.Text = "Personal info";
            // 
            // personInfoWithFilter
            // 
            this.personInfoWithFilter.FilterEnabled = true;
            this.personInfoWithFilter.Location = new System.Drawing.Point(4, 4);
            this.personInfoWithFilter.Margin = new System.Windows.Forms.Padding(4);
            this.personInfoWithFilter.Name = "personInfoWithFilter";
            this.personInfoWithFilter.ShowAddPerson = true;
            this.personInfoWithFilter.Size = new System.Drawing.Size(1314, 528);
            this.personInfoWithFilter.TabIndex = 2;
            // 
            // NextButton
            // 
            this.NextButton.BackColor = System.Drawing.Color.Transparent;
            this.NextButton.BorderRadius = 12;
            this.NextButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NextButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.NextButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.NextButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.NextButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.NextButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.NextButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.NextButton.ForeColor = System.Drawing.Color.White;
            this.NextButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.NextButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.NextButton.Image = global::DVLD_Project.Properties.Resources.icons8_next_50;
            this.NextButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.NextButton.Location = new System.Drawing.Point(845, 539);
            this.NextButton.Name = "NextButton";
            this.NextButton.ShadowDecoration.Depth = 8;
            this.NextButton.ShadowDecoration.Enabled = true;
            this.NextButton.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(2, 2, 5, 5);
            this.NextButton.Size = new System.Drawing.Size(127, 45);
            this.NextButton.TabIndex = 1;
            this.NextButton.Text = "  Next";
            this.NextButton.Click += new System.EventHandler(this.NextButton_Click);
            // 
            // LoginInfoPage
            // 
            this.LoginInfoPage.Controls.Add(this.SaveButton);
            this.LoginInfoPage.Controls.Add(this.chIsActive);
            this.LoginInfoPage.Controls.Add(this.guna2PictureBox4);
            this.LoginInfoPage.Controls.Add(this.TextconfirmPassword);
            this.LoginInfoPage.Controls.Add(this.label4);
            this.LoginInfoPage.Controls.Add(this.guna2PictureBox3);
            this.LoginInfoPage.Controls.Add(this.TextPassword);
            this.LoginInfoPage.Controls.Add(this.label3);
            this.LoginInfoPage.Controls.Add(this.TextUserName);
            this.LoginInfoPage.Controls.Add(this.guna2PictureBox1);
            this.LoginInfoPage.Controls.Add(this.label2);
            this.LoginInfoPage.Controls.Add(this.UserIDtxt);
            this.LoginInfoPage.Controls.Add(this.guna2PictureBox2);
            this.LoginInfoPage.Controls.Add(this.label1);
            this.LoginInfoPage.Location = new System.Drawing.Point(4, 29);
            this.LoginInfoPage.Margin = new System.Windows.Forms.Padding(4);
            this.LoginInfoPage.Name = "LoginInfoPage";
            this.LoginInfoPage.Size = new System.Drawing.Size(1305, 625);
            this.LoginInfoPage.TabIndex = 1;
            this.LoginInfoPage.Text = "LoginInfo";
            this.LoginInfoPage.UseVisualStyleBackColor = true;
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
            this.SaveButton.Location = new System.Drawing.Point(199, 326);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(108)))), ((int)(((byte)(215)))));
            this.SaveButton.ShadowDecoration.Color = System.Drawing.Color.Gray;
            this.SaveButton.ShadowDecoration.Depth = 5;
            this.SaveButton.ShadowDecoration.Enabled = true;
            this.SaveButton.Size = new System.Drawing.Size(141, 40);
            this.SaveButton.TabIndex = 49;
            this.SaveButton.Text = "     Save";
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // chIsActive
            // 
            this.chIsActive.AutoSize = true;
            this.chIsActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chIsActive.Location = new System.Drawing.Point(208, 275);
            this.chIsActive.Name = "chIsActive";
            this.chIsActive.Size = new System.Drawing.Size(108, 29);
            this.chIsActive.TabIndex = 37;
            this.chIsActive.Text = "Is Active";
            this.chIsActive.UseVisualStyleBackColor = true;
            // 
            // guna2PictureBox4
            // 
            this.guna2PictureBox4.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox4.Image")));
            this.guna2PictureBox4.ImageRotate = 0F;
            this.guna2PictureBox4.Location = new System.Drawing.Point(162, 214);
            this.guna2PictureBox4.Name = "guna2PictureBox4";
            this.guna2PictureBox4.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox4.TabIndex = 36;
            this.guna2PictureBox4.TabStop = false;
            // 
            // TextconfirmPassword
            // 
            this.TextconfirmPassword.BorderColor = System.Drawing.Color.LightGray;
            this.TextconfirmPassword.BorderRadius = 10;
            this.TextconfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextconfirmPassword.DefaultText = "";
            this.TextconfirmPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextconfirmPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextconfirmPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextconfirmPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextconfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextconfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextconfirmPassword.ForeColor = System.Drawing.Color.Black;
            this.TextconfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextconfirmPassword.Location = new System.Drawing.Point(208, 216);
            this.TextconfirmPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextconfirmPassword.Name = "TextconfirmPassword";
            this.TextconfirmPassword.PasswordChar = '\0';
            this.TextconfirmPassword.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextconfirmPassword.PlaceholderText = "";
            this.TextconfirmPassword.SelectedText = "";
            this.TextconfirmPassword.Size = new System.Drawing.Size(184, 34);
            this.TextconfirmPassword.TabIndex = 35;
            this.TextconfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TextconfirmPassword_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(2, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(152, 20);
            this.label4.TabIndex = 34;
            this.label4.Text = "Confirm Password:";
            // 
            // guna2PictureBox3
            // 
            this.guna2PictureBox3.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox3.Image")));
            this.guna2PictureBox3.ImageRotate = 0F;
            this.guna2PictureBox3.Location = new System.Drawing.Point(162, 172);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox3.TabIndex = 33;
            this.guna2PictureBox3.TabStop = false;
            // 
            // TextPassword
            // 
            this.TextPassword.BorderColor = System.Drawing.Color.LightGray;
            this.TextPassword.BorderRadius = 10;
            this.TextPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextPassword.DefaultText = "";
            this.TextPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextPassword.ForeColor = System.Drawing.Color.Black;
            this.TextPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextPassword.Location = new System.Drawing.Point(208, 172);
            this.TextPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextPassword.Name = "TextPassword";
            this.TextPassword.PasswordChar = '\0';
            this.TextPassword.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextPassword.PlaceholderText = "";
            this.TextPassword.SelectedText = "";
            this.TextPassword.Size = new System.Drawing.Size(184, 34);
            this.TextPassword.TabIndex = 32;
            this.TextPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TextPassword_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(45, 172);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 22);
            this.label3.TabIndex = 31;
            this.label3.Text = "Password:";
            // 
            // TextUserName
            // 
            this.TextUserName.BorderColor = System.Drawing.Color.LightGray;
            this.TextUserName.BorderRadius = 10;
            this.TextUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextUserName.DefaultText = "";
            this.TextUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextUserName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextUserName.ForeColor = System.Drawing.Color.Black;
            this.TextUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextUserName.Location = new System.Drawing.Point(208, 128);
            this.TextUserName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextUserName.Name = "TextUserName";
            this.TextUserName.PasswordChar = '\0';
            this.TextUserName.PlaceholderForeColor = System.Drawing.Color.Black;
            this.TextUserName.PlaceholderText = "";
            this.TextUserName.SelectedText = "";
            this.TextUserName.Size = new System.Drawing.Size(184, 34);
            this.TextUserName.TabIndex = 30;
            this.TextUserName.Validating += new System.ComponentModel.CancelEventHandler(this.TextUserName_Validating);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(162, 126);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 29;
            this.guna2PictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(45, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 22);
            this.label2.TabIndex = 28;
            this.label2.Text = "UserName:";
            // 
            // UserIDtxt
            // 
            this.UserIDtxt.AutoSize = true;
            this.UserIDtxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserIDtxt.Location = new System.Drawing.Point(184, 77);
            this.UserIDtxt.Name = "UserIDtxt";
            this.UserIDtxt.Size = new System.Drawing.Size(49, 29);
            this.UserIDtxt.TabIndex = 27;
            this.UserIDtxt.Text = "???";
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(128, 73);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 26;
            this.guna2PictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "UserID:";
            // 
            // Title
            // 
            this.Title.AutoSize = false;
            this.Title.BackColor = System.Drawing.Color.Transparent;
            this.Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.Color.Red;
            this.Title.Location = new System.Drawing.Point(446, 12);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(413, 50);
            this.Title.TabIndex = 11;
            this.Title.Text = "Add New User";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // AddorUpdateUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 789);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddorUpdateUserForm";
            this.Text = "Add or Update User";
            this.Load += new System.EventHandler(this.AddorUpdateUserForm_Load);
            this.tabControl.ResumeLayout(false);
            this.PersonainfoPage.ResumeLayout(false);
            this.LoginInfoPage.ResumeLayout(false);
            this.LoginInfoPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage PersonainfoPage;
        private System.Windows.Forms.TabPage LoginInfoPage;
        private Guna.UI2.WinForms.Guna2Button NextButton;
        private Guna.UI2.WinForms.Guna2HtmlLabel Title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label UserIDtxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox3;
        private Guna.UI2.WinForms.Guna2TextBox TextPassword;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox TextUserName;
        private System.Windows.Forms.CheckBox chIsActive;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox4;
        private Guna.UI2.WinForms.Guna2TextBox TextconfirmPassword;
        private System.Windows.Forms.Label label4;
        private PersonInfoWithFilter personInfoWithFilter;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private Guna.UI2.WinForms.Guna2Button SaveButton;
    }
}