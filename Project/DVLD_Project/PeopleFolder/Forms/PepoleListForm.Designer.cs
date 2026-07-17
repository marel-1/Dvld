namespace DVLD_Project
{
    partial class PepoleListForm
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
            this.peopleList1 = new DVLD_Project.PeopleList();
            this.SuspendLayout();
            // 
            // peopleList1
            // 
            this.peopleList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.peopleList1.Location = new System.Drawing.Point(0, 0);
            this.peopleList1.Name = "peopleList1";
            this.peopleList1.Size = new System.Drawing.Size(1859, 874);
            this.peopleList1.TabIndex = 0;
            // 
            // PepoleListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1859, 874);
            this.Controls.Add(this.peopleList1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PepoleListForm";
            this.Text = "Pepole List";
            this.ResumeLayout(false);

        }

        #endregion

        private PeopleList peopleList1;
    }
}