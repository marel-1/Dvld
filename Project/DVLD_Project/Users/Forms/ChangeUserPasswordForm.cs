using Business_Layer;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Users.Forms
{
    public partial class ChangeUserPasswordForm : Form
    {
        private int _ID;
      private  clsUser _User;
        public ChangeUserPasswordForm(int ID)
        {
            InitializeComponent();
            _ID=ID;
          
        }
        
        private void TextCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
           
            if (string.IsNullOrEmpty( TextCurrentPassword.Text))
            {
                e.Cancel = true;
                TextCurrentPassword.Focus();
                errorProvider.SetError(TextCurrentPassword, "Password is required.....");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextCurrentPassword, string.Empty);
            }

            if (_User.Password != TextCurrentPassword.Text.Trim())
            {
                e.Cancel = true;
                TextCurrentPassword.Focus();
                errorProvider.SetError(TextCurrentPassword, "The current password you entered is incorrect.");
              
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextCurrentPassword, string.Empty);

            }
        }
        private void _ValidatePasswordMatch()
        {
            if (TextConfirmPassowrd.Text.Trim() != TextNewPassword.Text.Trim())
            {
                errorProvider.SetError(TextConfirmPassowrd, "Passwords do not match.");
                SaveButton.Enabled = false;
            }
            else
            {
                errorProvider.SetError(TextConfirmPassowrd, string.Empty);
                SaveButton.Enabled = true;
            }
        }
        private void TextNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TextNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider.SetError(TextNewPassword, "Password is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextNewPassword, string.Empty);
            }
            _ValidatePasswordMatch();
        }

        private void TextConfirmPassowrd_Validating(object sender, CancelEventArgs e)
        {
           
            if (string.IsNullOrEmpty(TextConfirmPassowrd.Text))
            {
                e.Cancel = true;
                errorProvider.SetError(TextConfirmPassowrd, "Please confirm your password.");
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextConfirmPassowrd, string.Empty);
            }
            _ValidatePasswordMatch();
        }
        private bool _AreAllPasswordFieldsEmpty()
        {
            return string.IsNullOrWhiteSpace(TextConfirmPassowrd.Text) ||
                   string.IsNullOrWhiteSpace(TextNewPassword.Text) ||
                   string.IsNullOrWhiteSpace(TextCurrentPassword.Text);
        }
        private void _ClearPasswordFields()
        {
            TextCurrentPassword.Clear();
            TextNewPassword.Clear();
            TextConfirmPassowrd.Clear();
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_AreAllPasswordFieldsEmpty())
            {
                MessageBox.Show("Please fill in all password fields.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                return;
            }
            _User.Password = TextNewPassword.Text.Trim();
            if (_User.Save())
            {
                MessageBox.Show("Password changed successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                _ClearPasswordFields();
            }
            else
            {
                MessageBox.Show("Failed to update password. Please try again.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }




        }

        private void userInfoControl_Load(object sender, EventArgs e)
        {
            if (userInfoControl.LoadData(_ID) == false)
            {
                this.Close();
                return ;
            }

            _User = clsUser.FindUser(_ID);
            if (_User == null)
            {
                MessageBox.Show("User data is not available. Please log in again.",
                 "Error",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Error);
                this.Close();
                return ;
            }
           
        }
    }
}
