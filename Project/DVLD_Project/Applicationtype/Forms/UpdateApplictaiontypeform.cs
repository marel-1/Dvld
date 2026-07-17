using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Project.Applicationtype.Forms
{
    public partial class UpdateApplictaiontypeform : Form
    {
       private  clsApplicationtype _applicationtype;
        private int _ID;
        public UpdateApplictaiontypeform(int ID )
        {
            InitializeComponent();
            _ID= ID;
            
        }
      
      private   bool _IsAnyFieldEmpty()
        {
            return string.IsNullOrWhiteSpace(TextTitle.Text) || string.IsNullOrWhiteSpace(TextFees.Text);
        }

        private void TextFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (_IsAnyFieldEmpty())
            {
                MessageBox.Show(
                    "Please fill in all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            _applicationtype.Title = TextTitle.Text.Trim();
            _applicationtype.Fees = Convert.ToDecimal(TextFees.Text.Trim());
            if (_applicationtype.save())
            {
                MessageBox.Show(
                    "Application Type saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Failed to save Application Type. Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateApplictaiontypeform_Load(object sender, EventArgs e)
        {
            _applicationtype = clsApplicationtype.Find(_ID);
            if (_applicationtype == null)
            {
                MessageBox.Show(
        "Application Type was not found in the system.",
        "Not Found",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);


                this.Close();
                return ;

            }


            IDtxt.Text = _applicationtype.ID.ToString();
            TextTitle.Text = _applicationtype.Title;
            TextFees.Text = _applicationtype.Fees.ToString();
            

        }
    }
}
