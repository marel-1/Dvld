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

namespace DVLD_Project.Users.Forms
{
    public partial class ListUsers : Form
    {
        public ListUsers()
        {
            InitializeComponent();
            _LoadPeopleData();
            
        }
        private  DataTable dt;
        private DataView DV;
        private void _LoadPeopleData()
        {

            dt = Business_Layer.clsUser.GetUsers();

            dataGridView1.DataSource = dt;
            txtRecords.Text = dataGridView1.RowCount.ToString();
          
        }
        private void ApplyFilter(string SearchText)
        {
            string f = "";
            DV = new DataView(dt);
           




           

            if (SearchText != "")
            {





                 f = "CONVERT([" + ComboBox.SelectedItem.ToString() + "], 'System.String') LIKE '%" + SearchText + "%'";



                DV.RowFilter = f;
                dataGridView1.DataSource = DV;
            }

            else 
            {
                DV.Sort = ComboBox.SelectedItem.ToString() + " ASC";
                dataGridView1.DataSource = DV;
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(TextBox.Text);
        }
        private void _FilterByActiveStatus()
        {
            if (cbIsactive.Text == "Yes")
            {
                ApplyFilter("True");
            }
            else if (cbIsactive.Text == "No")
            {
                ApplyFilter("False");
            }
        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboBox.Text == "Is Active")
            {
                cbIsactive.SelectedIndex = 0;
                cbIsactive.Visible = true;
                TextBox.Visible = false;
                _FilterByActiveStatus();


            }
            else
            {
                cbIsactive.Visible = false;
                TextBox.Visible = true;
                ApplyFilter(TextBox.Text);
            }
           
        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            _OpenAddOrUpdateUserForm(-1);

        }

        private void cbIsactive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterByActiveStatus();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeUserPasswordForm form = new ChangeUserPasswordForm((int)dataGridView1.CurrentRow.
                Cells["User ID"].
                Value);
           
             form.ShowDialog();
            _RefreshUsersData();

        }
        private void _OpenAddOrUpdateUserForm(int ID)
        {
            AddorUpdateUserForm form = new AddorUpdateUserForm(ID);
            form.Size = new Size(1177, 740);
              form.ShowDialog();
            _RefreshUsersData();
        }
     private  void _RefreshUsersData(){
            _LoadPeopleData();
            TextBox.Text = "";
            ComboBox.SelectedIndex = 0;
            ApplyFilter(TextBox.Text);

        }
        private void showUserDeatilsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfoForm form = new UserInfoForm((int)dataGridView1.CurrentRow.
                Cells["User ID"].Value);
                form.ShowDialog();
            _RefreshUsersData();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _OpenAddOrUpdateUserForm((int)dataGridView1.CurrentRow.
                Cells["User ID"].Value);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsUser.DeleteUser((int)dataGridView1.CurrentRow.Cells["User ID"].Value))
            {
                MessageBox.Show(
                    "User deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                _RefreshUsersData();

            }
            else
            {
                MessageBox.Show(
                    "Failed to delete user.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
