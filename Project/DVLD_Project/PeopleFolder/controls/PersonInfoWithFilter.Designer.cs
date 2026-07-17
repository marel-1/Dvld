namespace DVLD_Project
{
    partial class PersonInfoWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.personInfoControl = new DVLD_Project.PersonInfoControl();
            this.AddPersonButton = new Guna.UI2.WinForms.Guna2Button();
            this.SearchButton = new Guna.UI2.WinForms.Guna2Button();
            this.FilterLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.FilterBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.FilterTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // personInfoControl
            // 
            this.personInfoControl.BackColor = System.Drawing.Color.White;
            this.personInfoControl.Location = new System.Drawing.Point(3, 85);
            this.personInfoControl.Name = "personInfoControl";
            this.personInfoControl.Size = new System.Drawing.Size(1026, 641);
            this.personInfoControl.TabIndex = 0;
            // 
            // AddPersonButton
            // 
            this.AddPersonButton.BorderRadius = 15;
            this.AddPersonButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddPersonButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddPersonButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddPersonButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddPersonButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.AddPersonButton.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddPersonButton.ForeColor = System.Drawing.Color.White;
            this.AddPersonButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.AddPersonButton.Image = global::DVLD_Project.Properties.Resources.icons8_add_user_48;
            this.AddPersonButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.AddPersonButton.Location = new System.Drawing.Point(699, 20);
            this.AddPersonButton.Name = "AddPersonButton";
            this.AddPersonButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.AddPersonButton.Size = new System.Drawing.Size(165, 45);
            this.AddPersonButton.TabIndex = 11;
            this.AddPersonButton.Text = "Add Person";
            this.AddPersonButton.Click += new System.EventHandler(this.AddPersonButton_Click);
            // 
            // SearchButton
            // 
            this.SearchButton.BorderRadius = 15;
            this.SearchButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SearchButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SearchButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SearchButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SearchButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.SearchButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.ForeColor = System.Drawing.Color.White;
            this.SearchButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.SearchButton.Image = global::DVLD_Project.Properties.Resources.icons8_search_50;
            this.SearchButton.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.SearchButton.Location = new System.Drawing.Point(524, 20);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.SearchButton.Size = new System.Drawing.Size(169, 45);
            this.SearchButton.TabIndex = 12;
            this.SearchButton.Text = "Search";
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // FilterLabel
            // 
            this.FilterLabel.AutoSize = false;
            this.FilterLabel.BackColor = System.Drawing.Color.Transparent;
            this.FilterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FilterLabel.ForeColor = System.Drawing.Color.Black;
            this.FilterLabel.Location = new System.Drawing.Point(56, 25);
            this.FilterLabel.Name = "FilterLabel";
            this.FilterLabel.Size = new System.Drawing.Size(102, 45);
            this.FilterLabel.TabIndex = 13;
            this.FilterLabel.Text = "Filter by:";
            // 
            // FilterBox
            // 
            this.FilterBox.AllowDrop = true;
            this.FilterBox.BackColor = System.Drawing.SystemColors.Control;
            this.FilterBox.BorderColor = System.Drawing.Color.LightGray;
            this.FilterBox.BorderRadius = 12;
            this.FilterBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.FilterBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FilterBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FilterBox.ForeColor = System.Drawing.Color.Black;
            this.FilterBox.ItemHeight = 30;
            this.FilterBox.Items.AddRange(new object[] {
            "Person ID",
            "National No"});
            this.FilterBox.ItemsAppearance.BackColor = System.Drawing.Color.White;
            this.FilterBox.ItemsAppearance.ForeColor = System.Drawing.Color.Black;
            this.FilterBox.ItemsAppearance.SelectedBackColor = System.Drawing.Color.RoyalBlue;
            this.FilterBox.ItemsAppearance.SelectedForeColor = System.Drawing.Color.White;
            this.FilterBox.Location = new System.Drawing.Point(164, 25);
            this.FilterBox.Name = "FilterBox";
            this.FilterBox.Size = new System.Drawing.Size(163, 36);
            this.FilterBox.StartIndex = 0;
            this.FilterBox.TabIndex = 14;
            // 
            // FilterTextBox
            // 
            this.FilterTextBox.BorderColor = System.Drawing.Color.LightGray;
            this.FilterTextBox.BorderRadius = 10;
            this.FilterTextBox.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.FilterTextBox.DefaultText = "";
            this.FilterTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.FilterTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.FilterTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.FilterTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.FilterTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FilterTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.FilterTextBox.Location = new System.Drawing.Point(333, 20);
            this.FilterTextBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.FilterTextBox.Name = "FilterTextBox";
            this.FilterTextBox.PasswordChar = '\0';
            this.FilterTextBox.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.FilterTextBox.PlaceholderText = "   ";
            this.FilterTextBox.SelectedText = "";
            this.FilterTextBox.Size = new System.Drawing.Size(172, 50);
            this.FilterTextBox.TabIndex = 15;
            this.FilterTextBox.UseWaitCursor = true;
            this.FilterTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FilterTextBox_KeyPress);
            // 
            // PersonInfoWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.FilterTextBox);
            this.Controls.Add(this.FilterBox);
            this.Controls.Add(this.FilterLabel);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.AddPersonButton);
            this.Controls.Add(this.personInfoControl);
            this.Name = "PersonInfoWithFilter";
            this.Size = new System.Drawing.Size(1035, 528);
            this.ResumeLayout(false);

        }

        #endregion

        private PersonInfoControl personInfoControl;
        private Guna.UI2.WinForms.Guna2Button AddPersonButton;
        private Guna.UI2.WinForms.Guna2Button SearchButton;
        private Guna.UI2.WinForms.Guna2HtmlLabel FilterLabel;
        private Guna.UI2.WinForms.Guna2ComboBox FilterBox;
        private Guna.UI2.WinForms.Guna2TextBox FilterTextBox;
    }
}
