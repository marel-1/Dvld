namespace DVLD_Project.License.Forms
{
    partial class ReplaceLostOrDamagedLicenseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReplaceLostOrDamagedLicenseForm));
            this.licenseinfoWithFilterControl1 = new DVLD_Project.Local_Driving_License.controls.LicenseinfoWithFilterControl();
            this.Title = new System.Windows.Forms.Label();
            this.gbReplacementFor = new System.Windows.Forms.GroupBox();
            this.RLost = new System.Windows.Forms.RadioButton();
            this.RDamaged = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Usertxt = new System.Windows.Forms.Label();
            this.guna2PictureBox11 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.ReplacedLicenseIDtxt = new System.Windows.Forms.Label();
            this.ApplicationFeestxt = new System.Windows.Forms.Label();
            this.guna2PictureBox7 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ApplicationDatetxt = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.LRApplicationIDtxt = new System.Windows.Forms.Label();
            this.guna2PictureBox4 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ReplaceButton = new Guna.UI2.WinForms.Guna2Button();
            this.showNewLicenseInfolabe = new System.Windows.Forms.LinkLabel();
            this.gbReplacementFor.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // licenseinfoWithFilterControl1
            // 
            this.licenseinfoWithFilterControl1.FilterEnabled = true;
            this.licenseinfoWithFilterControl1.Location = new System.Drawing.Point(3, 102);
            this.licenseinfoWithFilterControl1.Name = "licenseinfoWithFilterControl1";
            this.licenseinfoWithFilterControl1.Size = new System.Drawing.Size(1292, 834);
            this.licenseinfoWithFilterControl1.TabIndex = 1;
            this.licenseinfoWithFilterControl1.OnLicenseSelected += new System.Action<int>(this.licenseinfoWithFilterControl1_OnLicenseSelected);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.BackColor = System.Drawing.SystemColors.Control;
            this.Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.Color.Red;
            this.Title.Location = new System.Drawing.Point(225, 32);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(606, 51);
            this.Title.TabIndex = 2;
            this.Title.Text = "Replacement For Lost License";
            // 
            // gbReplacementFor
            // 
            this.gbReplacementFor.Controls.Add(this.RLost);
            this.gbReplacementFor.Controls.Add(this.RDamaged);
            this.gbReplacementFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbReplacementFor.Location = new System.Drawing.Point(530, 113);
            this.gbReplacementFor.Name = "gbReplacementFor";
            this.gbReplacementFor.Size = new System.Drawing.Size(427, 118);
            this.gbReplacementFor.TabIndex = 3;
            this.gbReplacementFor.TabStop = false;
            this.gbReplacementFor.Text = "Replacement for";
            // 
            // RLost
            // 
            this.RLost.AutoSize = true;
            this.RLost.Location = new System.Drawing.Point(233, 38);
            this.RLost.Name = "RLost";
            this.RLost.Size = new System.Drawing.Size(132, 26);
            this.RLost.TabIndex = 1;
            this.RLost.TabStop = true;
            this.RLost.Text = "Lost License";
            this.RLost.UseVisualStyleBackColor = true;
            this.RLost.CheckedChanged += new System.EventHandler(this.RLost_CheckedChanged);
            // 
            // RDamaged
            // 
            this.RDamaged.AutoSize = true;
            this.RDamaged.Location = new System.Drawing.Point(17, 38);
            this.RDamaged.Name = "RDamaged";
            this.RDamaged.Size = new System.Drawing.Size(175, 26);
            this.RDamaged.TabIndex = 0;
            this.RDamaged.TabStop = true;
            this.RDamaged.Text = "Damaged License";
            this.RDamaged.UseVisualStyleBackColor = true;
            this.RDamaged.CheckedChanged += new System.EventHandler(this.RDamaged_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.Usertxt);
            this.groupBox2.Controls.Add(this.guna2PictureBox11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.ReplacedLicenseIDtxt);
            this.groupBox2.Controls.Add(this.ApplicationFeestxt);
            this.groupBox2.Controls.Add(this.guna2PictureBox7);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.guna2PictureBox2);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.ApplicationDatetxt);
            this.groupBox2.Controls.Add(this.guna2PictureBox1);
            this.groupBox2.Controls.Add(this.guna2HtmlLabel1);
            this.groupBox2.Controls.Add(this.LRApplicationIDtxt);
            this.groupBox2.Controls.Add(this.guna2PictureBox4);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(1301, 243);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(411, 408);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Application Info for License Replacement";
            // 
            // Usertxt
            // 
            this.Usertxt.AutoSize = true;
            this.Usertxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usertxt.Location = new System.Drawing.Point(250, 271);
            this.Usertxt.Name = "Usertxt";
            this.Usertxt.Size = new System.Drawing.Size(49, 29);
            this.Usertxt.TabIndex = 145;
            this.Usertxt.Text = "???";
            // 
            // guna2PictureBox11
            // 
            this.guna2PictureBox11.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox11.Image = global::DVLD_Project.Properties.Resources.user__1_;
            this.guna2PictureBox11.ImageRotate = 0F;
            this.guna2PictureBox11.Location = new System.Drawing.Point(185, 264);
            this.guna2PictureBox11.Name = "guna2PictureBox11";
            this.guna2PictureBox11.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox11.TabIndex = 144;
            this.guna2PictureBox11.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 271);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 16);
            this.label10.TabIndex = 143;
            this.label10.Text = "Created By:";
            // 
            // ReplacedLicenseIDtxt
            // 
            this.ReplacedLicenseIDtxt.AutoSize = true;
            this.ReplacedLicenseIDtxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReplacedLicenseIDtxt.Location = new System.Drawing.Point(253, 221);
            this.ReplacedLicenseIDtxt.Name = "ReplacedLicenseIDtxt";
            this.ReplacedLicenseIDtxt.Size = new System.Drawing.Size(40, 22);
            this.ReplacedLicenseIDtxt.TabIndex = 102;
            this.ReplacedLicenseIDtxt.Text = "???";
            // 
            // ApplicationFeestxt
            // 
            this.ApplicationFeestxt.AutoSize = true;
            this.ApplicationFeestxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplicationFeestxt.Location = new System.Drawing.Point(243, 163);
            this.ApplicationFeestxt.Name = "ApplicationFeestxt";
            this.ApplicationFeestxt.Size = new System.Drawing.Size(50, 29);
            this.ApplicationFeestxt.TabIndex = 93;
            this.ApplicationFeestxt.Text = "??$";
            // 
            // guna2PictureBox7
            // 
            this.guna2PictureBox7.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox7.Image")));
            this.guna2PictureBox7.ImageRotate = 0F;
            this.guna2PictureBox7.Location = new System.Drawing.Point(185, 213);
            this.guna2PictureBox7.Name = "guna2PictureBox7";
            this.guna2PictureBox7.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox7.TabIndex = 101;
            this.guna2PictureBox7.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 221);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 16);
            this.label3.TabIndex = 100;
            this.label3.Text = "Replaced LicenseID:";
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox2.Image = global::DVLD_Project.Properties.Resources.icons8_pay_64;
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(185, 156);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 92;
            this.guna2PictureBox2.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 16);
            this.label5.TabIndex = 91;
            this.label5.Text = "Application Fees:";
            // 
            // DetainDatetxt
            // 
            this.ApplicationDatetxt.AutoSize = true;
            this.ApplicationDatetxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplicationDatetxt.Location = new System.Drawing.Point(245, 114);
            this.ApplicationDatetxt.Name = "DetainDatetxt";
            this.ApplicationDatetxt.Size = new System.Drawing.Size(32, 18);
            this.ApplicationDatetxt.TabIndex = 87;
            this.ApplicationDatetxt.Text = "???";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::DVLD_Project.Properties.Resources.calendar__1_;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(185, 100);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 86;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Black;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(6, 114);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(151, 22);
            this.guna2HtmlLabel1.TabIndex = 85;
            this.guna2HtmlLabel1.Text = "Application Date:";
            // 
            // LRApplicationIDtxt
            // 
            this.LRApplicationIDtxt.AutoSize = true;
            this.LRApplicationIDtxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LRApplicationIDtxt.Location = new System.Drawing.Point(237, 52);
            this.LRApplicationIDtxt.Name = "LRApplicationIDtxt";
            this.LRApplicationIDtxt.Size = new System.Drawing.Size(40, 22);
            this.LRApplicationIDtxt.TabIndex = 78;
            this.LRApplicationIDtxt.Text = "???";
            // 
            // guna2PictureBox4
            // 
            this.guna2PictureBox4.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox4.Image")));
            this.guna2PictureBox4.ImageRotate = 0F;
            this.guna2PictureBox4.Location = new System.Drawing.Point(185, 44);
            this.guna2PictureBox4.Name = "guna2PictureBox4";
            this.guna2PictureBox4.Size = new System.Drawing.Size(40, 36);
            this.guna2PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox4.TabIndex = 77;
            this.guna2PictureBox4.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 16);
            this.label4.TabIndex = 76;
            this.label4.Text = "L.R.Application ID:";
            // 
            // ReplaceButton
            // 
            this.ReplaceButton.Animated = true;
            this.ReplaceButton.BackColor = System.Drawing.Color.Transparent;
            this.ReplaceButton.BorderRadius = 12;
            this.ReplaceButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ReplaceButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ReplaceButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ReplaceButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ReplaceButton.Enabled = false;
            this.ReplaceButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.ReplaceButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ReplaceButton.ForeColor = System.Drawing.Color.White;
            this.ReplaceButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(136)))), ((int)(((byte)(56)))));
            this.ReplaceButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.ReplaceButton.Image = global::DVLD_Project.Properties.Resources.license1;
            this.ReplaceButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.ReplaceButton.Location = new System.Drawing.Point(1393, 730);
            this.ReplaceButton.Name = "ReplaceButton";
            this.ReplaceButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(110)))), ((int)(((byte)(46)))));
            this.ReplaceButton.ShadowDecoration.Color = System.Drawing.Color.Gray;
            this.ReplaceButton.ShadowDecoration.Depth = 5;
            this.ReplaceButton.ShadowDecoration.Enabled = true;
            this.ReplaceButton.Size = new System.Drawing.Size(237, 55);
            this.ReplaceButton.TabIndex = 129;
            this.ReplaceButton.Text = "Issue Replacement";
            this.ReplaceButton.Click += new System.EventHandler(this.ReplaceButton_Click);
            // 
            // showNewLicenseInfolabe
            // 
            this.showNewLicenseInfolabe.AutoSize = true;
            this.showNewLicenseInfolabe.Enabled = false;
            this.showNewLicenseInfolabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showNewLicenseInfolabe.Location = new System.Drawing.Point(963, 206);
            this.showNewLicenseInfolabe.Name = "showNewLicenseInfolabe";
            this.showNewLicenseInfolabe.Size = new System.Drawing.Size(212, 25);
            this.showNewLicenseInfolabe.TabIndex = 130;
            this.showNewLicenseInfolabe.TabStop = true;
            this.showNewLicenseInfolabe.Text = "show New License Info";
            this.showNewLicenseInfolabe.Click += new System.EventHandler(this.showNewLicenseInfolabe_Click);
            // 
            // ReplaceLostOrDamagedLicenseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1718, 940);
            this.Controls.Add(this.showNewLicenseInfolabe);
            this.Controls.Add(this.ReplaceButton);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbReplacementFor);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.licenseinfoWithFilterControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReplaceLostOrDamagedLicenseForm";
            this.Text = "Replace Lost Or Damaged License";
            this.Load += new System.EventHandler(this.ReplaceLostOrDamagedLicenseForm_Load);
            this.gbReplacementFor.ResumeLayout(false);
            this.gbReplacementFor.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Local_Driving_License.controls.LicenseinfoWithFilterControl licenseinfoWithFilterControl1;
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.GroupBox gbReplacementFor;
        private System.Windows.Forms.RadioButton RLost;
        private System.Windows.Forms.RadioButton RDamaged;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label LRApplicationIDtxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label ApplicationDatetxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private System.Windows.Forms.Label ApplicationFeestxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label ReplacedLicenseIDtxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Usertxt;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox11;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2Button ReplaceButton;
        private System.Windows.Forms.LinkLabel showNewLicenseInfolabe;
    }
}