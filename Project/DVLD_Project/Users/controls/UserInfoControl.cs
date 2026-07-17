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

namespace DVLD_Project.Users.controls
{
    public partial class UserInfoControl : UserControl
    {
        public UserInfoControl()
        {
            InitializeComponent();
        }
        private clsUser _User;
        private int _ID;
        public int ID { get { return _ID; } }
        public bool LoadData(int Id)
        {
            _ID = Id;
            _User = clsUser.FindUser(_ID);
            if (_User == null)
            {
                MessageBox.Show("User is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (personInfoControl.LoadPersonInfo(_User.PersonID) == false)
            {
                return false;
            }
            _LoadUserData();
            return true;
        }
        private void _LoadUserData()
        {
            TextUserID.Text = _User.UserID.ToString();
            TextUserName.Text = _User.UserName;

            TextIsActive.Text = _User.IsActive ? "Yes" : "NO";
        }
    }

}