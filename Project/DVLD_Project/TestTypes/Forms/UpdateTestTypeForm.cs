using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Business_Layer.clsTestType;

namespace DVLD_Project.TestTypes.Forms
{
    public partial class UpdateTestTypeForm : Form
    {
        private enTestType _ID;
        private clsTestType _TestType;
        public UpdateTestTypeForm(int ID)
        {
            InitializeComponent();
            _ID = (enTestType) ID;
        }
       

        private void UpdateTestTypeForm_Load(object sender, EventArgs e)
        {
            _TestType = clsTestType.Find(_ID);
            if (_TestType == null)
            {
                MessageBox.Show(
                    "Test type is not selected.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                this.Close();
                return;
            }
            IDtxt.Text = ((int)_TestType.ID).ToString();
            TextTitle.Text = _TestType.Title;
            TextFees.Text = _TestType.Fees.ToString();
            TextDescription.Text = _TestType.Description;
        }

        private void TextFees_KeyPress(object sender, KeyPressEventArgs e)
        {
           if( e.KeyChar == '.')
            {
                if (TextFees.Text.Contains('.'))
                {
                    e.Handled = true;
                }
                return;
            }
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private bool _IsAnyFieldEmpty()
        {
            return string.IsNullOrWhiteSpace(TextTitle.Text) || string.IsNullOrWhiteSpace(TextFees.Text)||
              string.IsNullOrWhiteSpace(TextDescription.Text);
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
            _TestType.Title=TextTitle.Text.Trim();
            _TestType.Description = TextDescription.Text;
            _TestType.Fees = Convert.ToDecimal(TextFees.Text);
            if (_TestType.Save())
            {
                MessageBox.Show(
                    "Data saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "Data failed to save.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
    }
}