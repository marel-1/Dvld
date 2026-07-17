namespace DVLD_Project.DetainedLicense
{
    partial class MangeDetainLicenseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MangeDetainLicenseForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showPersonDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtRecords = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbIsactive = new System.Windows.Forms.ComboBox();
            this.ReleaseButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.DetainButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.TextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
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
            this.dataGridView1.Location = new System.Drawing.Point(2, 185);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "InternationdataGridView";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1713, 320);
            this.dataGridView1.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonDetailsToolStripMenuItem,
            this.showLicenseDetailsToolStripMenuItem,
            this.showLicenseHistoryToolStripMenuItem,
            this.releaseDetainedLicensesToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(261, 108);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // showPersonDetailsToolStripMenuItem
            // 
            this.showPersonDetailsToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.information;
            this.showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
            this.showPersonDetailsToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.showPersonDetailsToolStripMenuItem.Text = "Show Person Details";
            this.showPersonDetailsToolStripMenuItem.Click += new System.EventHandler(this.showPersonDetailsToolStripMenuItem_Click);
            // 
            // showLicenseDetailsToolStripMenuItem
            // 
            this.showLicenseDetailsToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.license__1_;
            this.showLicenseDetailsToolStripMenuItem.Name = "showLicenseDetailsToolStripMenuItem";
            this.showLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.showLicenseDetailsToolStripMenuItem.Text = "Show License Details";
            this.showLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.showLicenseDetailsToolStripMenuItem_Click);
            // 
            // showLicenseHistoryToolStripMenuItem
            // 
            this.showLicenseHistoryToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.license__3_1;
            this.showLicenseHistoryToolStripMenuItem.Name = "showLicenseHistoryToolStripMenuItem";
            this.showLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.showLicenseHistoryToolStripMenuItem.Text = "Show License History";
            this.showLicenseHistoryToolStripMenuItem.Click += new System.EventHandler(this.showLicenseHistoryToolStripMenuItem_Click);
            // 
            // releaseDetainedLicensesToolStripMenuItem
            // 
            this.releaseDetainedLicensesToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources._unsafe;
            this.releaseDetainedLicensesToolStripMenuItem.Name = "releaseDetainedLicensesToolStripMenuItem";
            this.releaseDetainedLicensesToolStripMenuItem.Size = new System.Drawing.Size(260, 26);
            this.releaseDetainedLicensesToolStripMenuItem.Text = "Release  Detained Licenses";
            this.releaseDetainedLicensesToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedLicensesToolStripMenuItem_Click);
            // 
            // txtLocalRecords
            // 
            this.txtRecords.AutoSize = true;
            this.txtRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecords.Location = new System.Drawing.Point(111, 529);
            this.txtRecords.Name = "txtLocalRecords";
            this.txtRecords.Size = new System.Drawing.Size(18, 20);
            this.txtRecords.TabIndex = 17;
            this.txtRecords.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 529);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 22);
            this.label2.TabIndex = 16;
            this.label2.Text = "# Records:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(584, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(374, 36);
            this.label1.TabIndex = 19;
            this.label1.Text = "Manage Detained Licenses";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Black;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(12, 119);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(72, 31);
            this.guna2HtmlLabel1.TabIndex = 22;
            this.guna2HtmlLabel1.Text = "Filter by:";
            // 
            // ComboBox
            // 
            this.ComboBox.AllowDrop = true;
            this.ComboBox.BackColor = System.Drawing.SystemColors.Control;
            this.ComboBox.BorderColor = System.Drawing.Color.LightGray;
            this.ComboBox.BorderRadius = 12;
            this.ComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ComboBox.ForeColor = System.Drawing.Color.Black;
            this.ComboBox.ItemHeight = 30;
            this.ComboBox.Items.AddRange(new object[] {
            "D.ID",
            "L.ID",
            "D.D",
            "Is Released",
            "Fine Fees",
            "Release Date",
            "N.No",
            "Full Name",
            "Release App.ID"});
            this.ComboBox.ItemsAppearance.BackColor = System.Drawing.Color.White;
            this.ComboBox.ItemsAppearance.ForeColor = System.Drawing.Color.Black;
            this.ComboBox.ItemsAppearance.SelectedBackColor = System.Drawing.Color.RoyalBlue;
            this.ComboBox.ItemsAppearance.SelectedForeColor = System.Drawing.Color.White;
            this.ComboBox.Location = new System.Drawing.Point(89, 114);
            this.ComboBox.Name = "ComboBox";
            this.ComboBox.Size = new System.Drawing.Size(172, 36);
            this.ComboBox.StartIndex = 0;
            this.ComboBox.TabIndex = 20;
            this.ComboBox.SelectedIndexChanged += new System.EventHandler(this.ComboBox_SelectedIndexChanged);
            // 
            // cbIsactive
            // 
            this.cbIsactive.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsactive.FormattingEnabled = true;
            this.cbIsactive.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cbIsactive.Location = new System.Drawing.Point(289, 117);
            this.cbIsactive.Name = "cbIsactive";
            this.cbIsactive.Size = new System.Drawing.Size(121, 33);
            this.cbIsactive.TabIndex = 23;
            this.cbIsactive.Visible = false;
            this.cbIsactive.SelectedIndexChanged += new System.EventHandler(this.cbIsactive_SelectedIndexChanged);
            // 
            // ReleaseButton
            // 
            this.ReleaseButton.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ReleaseButton.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.ReleaseButton.Image = ((System.Drawing.Image)(resources.GetObject("ReleaseButton.Image")));
            this.ReleaseButton.ImageOffset = new System.Drawing.Point(0, 0);
            this.ReleaseButton.ImageRotate = 0F;
            this.ReleaseButton.Location = new System.Drawing.Point(1549, 105);
            this.ReleaseButton.Name = "ReleaseButton";
            this.ReleaseButton.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ReleaseButton.Size = new System.Drawing.Size(80, 74);
            this.ReleaseButton.TabIndex = 25;
            this.ReleaseButton.Click += new System.EventHandler(this.ReleaseButton_Click);
            // 
            // DetainButton
            // 
            this.DetainButton.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.DetainButton.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.DetainButton.Image = ((System.Drawing.Image)(resources.GetObject("DetainButton.Image")));
            this.DetainButton.ImageOffset = new System.Drawing.Point(0, 0);
            this.DetainButton.ImageRotate = 0F;
            this.DetainButton.Location = new System.Drawing.Point(1635, 105);
            this.DetainButton.Name = "DetainButton";
            this.DetainButton.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.DetainButton.Size = new System.Drawing.Size(80, 74);
            this.DetainButton.TabIndex = 24;
            this.DetainButton.Click += new System.EventHandler(this.DetainButton_Click);
            // 
            // TextBox
            // 
            this.TextBox.BorderColor = System.Drawing.Color.LightGray;
            this.TextBox.BorderRadius = 10;
            this.TextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextBox.DefaultText = "";
            this.TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBox.IconLeft = global::DVLD_Project.Properties.Resources.icons8_search_50;
            this.TextBox.Location = new System.Drawing.Point(267, 114);
            this.TextBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TextBox.Name = "TextBox";
            this.TextBox.PasswordChar = '\0';
            this.TextBox.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.TextBox.PlaceholderText = "       Search   ";
            this.TextBox.SelectedText = "";
            this.TextBox.Size = new System.Drawing.Size(172, 50);
            this.TextBox.TabIndex = 21;
            this.TextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(655, -6);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(217, 131);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 18;
            this.guna2PictureBox1.TabStop = false;
            // 
            // MangeDetainLicenseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1744, 613);
            this.Controls.Add(this.ReleaseButton);
            this.Controls.Add(this.DetainButton);
            this.Controls.Add(this.cbIsactive);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.TextBox);
            this.Controls.Add(this.ComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.txtRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MangeDetainLicenseForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Mange Detain License";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label txtRecords;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2TextBox TextBox;
        private Guna.UI2.WinForms.Guna2ComboBox ComboBox;
        private System.Windows.Forms.ComboBox cbIsactive;
        private Guna.UI2.WinForms.Guna2ImageButton DetainButton;
        private Guna.UI2.WinForms.Guna2ImageButton ReleaseButton;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showPersonDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicensesToolStripMenuItem;
    }
}