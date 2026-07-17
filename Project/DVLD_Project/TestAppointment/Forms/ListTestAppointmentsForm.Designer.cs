namespace DVLD_Project.TestAppointment.Forms
{
    partial class ListTestAppointmentsForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRecords = new System.Windows.Forms.Label();
            this.Testtypetxt = new System.Windows.Forms.Label();
            this.AddNewAppoinetButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.TestTypeImage = new Guna.UI2.WinForms.Guna2PictureBox();
            this.drivingLicenseApplcationInfo1 = new DVLD_Project.Local_Driving_License.controls.DrivingLicenseApplcationInfo();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TestTypeImage)).BeginInit();
            this.SuspendLayout();
            // 
            // InternationdataGridView
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(6, 807);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "InternationdataGridView";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridView1.Size = new System.Drawing.Size(1077, 197);
            this.dataGridView1.TabIndex = 11;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(142, 56);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.edit;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(141, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.icons8_test_results_32;
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(141, 26);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 1007);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 22);
            this.label2.TabIndex = 14;
            this.label2.Text = "# Records:";
            // 
            // txtLocalRecords
            // 
            this.txtRecords.AutoSize = true;
            this.txtRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecords.Location = new System.Drawing.Point(219, 1009);
            this.txtRecords.Name = "txtLocalRecords";
            this.txtRecords.Size = new System.Drawing.Size(18, 20);
            this.txtRecords.TabIndex = 15;
            this.txtRecords.Text = "0";
            // 
            // Testtypetxt
            // 
            this.Testtypetxt.AutoSize = true;
            this.Testtypetxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Testtypetxt.ForeColor = System.Drawing.Color.DarkRed;
            this.Testtypetxt.Location = new System.Drawing.Point(58, 36);
            this.Testtypetxt.Name = "Testtypetxt";
            this.Testtypetxt.Size = new System.Drawing.Size(155, 32);
            this.Testtypetxt.TabIndex = 86;
            this.Testtypetxt.Text = "Vision Test";
            // 
            // AddNewAppoinetButton
            // 
            this.AddNewAppoinetButton.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddNewAppoinetButton.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddNewAppoinetButton.Image = global::DVLD_Project.Properties.Resources.icons8_add_properties_50;
            this.AddNewAppoinetButton.ImageOffset = new System.Drawing.Point(0, 0);
            this.AddNewAppoinetButton.ImageRotate = 0F;
            this.AddNewAppoinetButton.Location = new System.Drawing.Point(1015, 727);
            this.AddNewAppoinetButton.Name = "AddNewAppoinetButton";
            this.AddNewAppoinetButton.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.AddNewAppoinetButton.Size = new System.Drawing.Size(80, 74);
            this.AddNewAppoinetButton.TabIndex = 88;
            this.AddNewAppoinetButton.Click += new System.EventHandler(this.AddNewAppoinetButton_Click);
            // 
            // TestTypeImage
            // 
            this.TestTypeImage.Image = global::DVLD_Project.Properties.Resources.eye_test1;
            this.TestTypeImage.ImageRotate = 0F;
            this.TestTypeImage.Location = new System.Drawing.Point(321, 12);
            this.TestTypeImage.Name = "TestTypeImage";
            this.TestTypeImage.Size = new System.Drawing.Size(311, 91);
            this.TestTypeImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TestTypeImage.TabIndex = 84;
            this.TestTypeImage.TabStop = false;
            // 
            // drivingLicenseApplcationInfo1
            // 
            this.drivingLicenseApplcationInfo1.Location = new System.Drawing.Point(22, 94);
            this.drivingLicenseApplcationInfo1.Name = "drivingLicenseApplcationInfo1";
            this.drivingLicenseApplcationInfo1.Size = new System.Drawing.Size(1296, 645);
            this.drivingLicenseApplcationInfo1.TabIndex = 87;
            // 
            // ListTestAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1317, 1055);
            this.Controls.Add(this.AddNewAppoinetButton);
            this.Controls.Add(this.drivingLicenseApplcationInfo1);
            this.Controls.Add(this.Testtypetxt);
            this.Controls.Add(this.TestTypeImage);
            this.Controls.Add(this.txtRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListTestAppointmentsForm";
            this.Text = "List Test Appointments";
            this.Load += new System.EventHandler(this.ListTestAppointmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TestTypeImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label txtRecords;
        private Guna.UI2.WinForms.Guna2PictureBox TestTypeImage;
        private System.Windows.Forms.Label Testtypetxt;
        private Local_Driving_License.controls.DrivingLicenseApplcationInfo drivingLicenseApplcationInfo1;
        private Guna.UI2.WinForms.Guna2ImageButton AddNewAppoinetButton;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}