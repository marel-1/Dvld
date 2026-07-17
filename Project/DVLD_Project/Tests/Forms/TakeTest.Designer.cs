namespace DVLD_Project.Tests.Forms
{
    partial class TakeTest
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
            this.label7 = new System.Windows.Forms.Label();
            this.Notestxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2PictureBox8 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.RBFail = new System.Windows.Forms.RadioButton();
            this.RBPass = new System.Windows.Forms.RadioButton();
            this.guna2PictureBox7 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.SaveButton = new Guna.UI2.WinForms.Guna2Button();
            this.secheduledTestControl1 = new DVLD_Project.Tests.Control.SecheduledTestControl();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).BeginInit();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 657);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 22);
            this.label7.TabIndex = 111;
            this.label7.Text = "Test Result: ";
            // 
            // Notestxt
            // 
            this.Notestxt.BorderColor = System.Drawing.Color.LightGray;
            this.Notestxt.BorderRadius = 10;
            this.Notestxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Notestxt.DefaultText = "";
            this.Notestxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Notestxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Notestxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Notestxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Notestxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Notestxt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Notestxt.ForeColor = System.Drawing.Color.Black;
            this.Notestxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Notestxt.Location = new System.Drawing.Point(190, 703);
            this.Notestxt.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Notestxt.Multiline = true;
            this.Notestxt.Name = "Notestxt";
            this.Notestxt.PasswordChar = '\0';
            this.Notestxt.PlaceholderForeColor = System.Drawing.Color.Black;
            this.Notestxt.PlaceholderText = "";
            this.Notestxt.SelectedText = "";
            this.Notestxt.Size = new System.Drawing.Size(315, 105);
            this.Notestxt.TabIndex = 122;
            // 
            // guna2PictureBox8
            // 
            this.guna2PictureBox8.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox8.Image = global::DVLD_Project.Properties.Resources.sticky_notes;
            this.guna2PictureBox8.ImageRotate = 0F;
            this.guna2PictureBox8.Location = new System.Drawing.Point(128, 703);
            this.guna2PictureBox8.Name = "guna2PictureBox8";
            this.guna2PictureBox8.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox8.TabIndex = 121;
            this.guna2PictureBox8.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 703);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 22);
            this.label9.TabIndex = 120;
            this.label9.Text = "Notes: ";
            // 
            // RBFail
            // 
            this.RBFail.AutoSize = true;
            this.RBFail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBFail.Location = new System.Drawing.Point(267, 643);
            this.RBFail.Name = "RBFail";
            this.RBFail.Size = new System.Drawing.Size(60, 26);
            this.RBFail.TabIndex = 119;
            this.RBFail.TabStop = true;
            this.RBFail.Text = "Fail";
            this.RBFail.UseVisualStyleBackColor = true;
            // 
            // RBPass
            // 
            this.RBPass.AutoSize = true;
            this.RBPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBPass.Location = new System.Drawing.Point(190, 643);
            this.RBPass.Name = "RBPass";
            this.RBPass.Size = new System.Drawing.Size(71, 26);
            this.RBPass.TabIndex = 118;
            this.RBPass.TabStop = true;
            this.RBPass.Text = "Pass";
            this.RBPass.UseVisualStyleBackColor = true;
            // 
            // guna2PictureBox7
            // 
            this.guna2PictureBox7.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox7.Image = global::DVLD_Project.Properties.Resources.checklist;
            this.guna2PictureBox7.ImageRotate = 0F;
            this.guna2PictureBox7.Location = new System.Drawing.Point(139, 643);
            this.guna2PictureBox7.Name = "guna2PictureBox7";
            this.guna2PictureBox7.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox7.TabIndex = 117;
            this.guna2PictureBox7.TabStop = false;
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
            this.SaveButton.Location = new System.Drawing.Point(237, 842);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(108)))), ((int)(((byte)(215)))));
            this.SaveButton.ShadowDecoration.Color = System.Drawing.Color.Gray;
            this.SaveButton.ShadowDecoration.Depth = 5;
            this.SaveButton.ShadowDecoration.Enabled = true;
            this.SaveButton.Size = new System.Drawing.Size(160, 40);
            this.SaveButton.TabIndex = 123;
            this.SaveButton.Text = "     Save";
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // secheduledTestControl1
            // 
            this.secheduledTestControl1.BackColor = System.Drawing.Color.White;
            this.secheduledTestControl1.Location = new System.Drawing.Point(7, 12);
            this.secheduledTestControl1.Name = "secheduledTestControl1";
            this.secheduledTestControl1.Size = new System.Drawing.Size(518, 610);
            this.secheduledTestControl1.TabIndex = 124;
            this.secheduledTestControl1.TestTypeID = Business_Layer.clsTestType.enTestType.VisionTest;
            // 
            // TakeTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(528, 894);
            this.Controls.Add(this.secheduledTestControl1);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.Notestxt);
            this.Controls.Add(this.guna2PictureBox8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.RBFail);
            this.Controls.Add(this.RBPass);
            this.Controls.Add(this.guna2PictureBox7);
            this.Controls.Add(this.label7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TakeTest";
            this.Text = "Take Test";
            this.Load += new System.EventHandler(this.TakeTest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2TextBox Notestxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton RBFail;
        private System.Windows.Forms.RadioButton RBPass;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox7;
        private Guna.UI2.WinForms.Guna2Button SaveButton;
        private Control.SecheduledTestControl secheduledTestControl1;
    }
}