using Business_Layer;
using DVLD_Project.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class LogInForm : Form
    {
      private  Form1 F1;
        public LogInForm()
        {
            InitializeComponent();
            _Loaddata();
        }
        void _Loaddata()
        {
            string password = "";
            string username = "";
           if(clsGlobal.GetStoredCredential(ref username,ref password))
            {
                TextUserName.Text = username;
                TextPassword.Text= password;
                if (!_ISEmpty())
                checkRemembrMe.Checked = true;
                return;

            }
            checkRemembrMe.Checked = false;
        }
        private bool _ISEmpty()
        {
            return TextUserName.Text == "" || TextPassword.Text == "";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (_ISEmpty())
            {
                return;
            }
            clsUser user = clsUser.FindUser(TextUserName.Text.Trim(), TextPassword.Text.Trim());
            if (user != null)
            {
                
                if (user.IsActive == true)
                {
                    if (checkRemembrMe.Checked == true)
                    {
                        clsGlobal.RememberUsernameAndPassword(TextUserName.Text, TextPassword.Text);
                    }
                    else
                    {
                        clsGlobal.RememberUsernameAndPassword("", "");
                    }
                    clsGlobal.CurrentUser= user;
                     F1 = new Form1();
                    F1.RequestCloseMenu += _CloseLoginForm;
                    F1.RequestShowMenu += _ShowLoginForm;
                    this.Hide();
                    F1.ShowDialog();
                    
                }
                else
                {
                    TextUserName.Focus();
                    MessageBox.Show("Your Account is not active","Contact Admin",MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                TextUserName.Focus();
                MessageBox.Show("Invalid Username/Password", "Wrong Credintials", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private void _CloseLoginForm()
        {
            this.Close();
        }
       
        private void _ClearLoginForm(){
            TextUserName.Text = "";
            TextPassword.Text = "";
            checkRemembrMe.Checked = false;
            clsGlobal.RememberUsernameAndPassword("", "");

        }
        private void _ShowLoginForm()
        {
            _ClearLoginForm();
                       
            
            this.Show();
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            _CloseLoginForm();
        }
    }
}