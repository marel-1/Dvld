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
    public partial class UserInfoForm : Form
    {
      private  int _ID;
        public UserInfoForm(int iD)
        {
            InitializeComponent();
            _ID = iD;
        }
       private void LoadData()
        {
            if (!userInfoControl.LoadData(_ID))
                this.Close();
           
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
