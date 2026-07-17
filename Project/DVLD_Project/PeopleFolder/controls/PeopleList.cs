using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;

namespace DVLD_Project
{
    public partial class PeopleList : UserControl
    {
        public PeopleList()
        {
            InitializeComponent();
        }
        private static DataTable dt;
        private DataView DV;
       private AddOrUpdatePersonForm addorUpdateperson;
        private void PeopleList_Load(object sender, EventArgs e)
        {
            _LoadPeopleData();
          



        }
        private void _LoadPeopleData()
        {

            dt = Business_Layer.clsPerson.GetPeople();

            dataGridView1.DataSource = dt;
            txtRecords.Text = dt.Rows.Count.ToString();
            TextBox.Text = "";
            ComboBox.SelectedIndex = 0;
        }





        private void TextBox_TextChanged(object sender, EventArgs e)
        {

            ApplyFilter(TextBox.Text);
        }
        private void ApplyFilter(string SearchText)
        {
           
            DV = new DataView(dt);


            if (SearchText != "")
            {





                string f = "CONVERT([" + ComboBox.SelectedItem.ToString() + "], 'System.String') LIKE '%" + SearchText + "%'";



                DV.RowFilter = f;
                dataGridView1.DataSource = DV;
            }

            else
            {
                DV.Sort = ComboBox.SelectedItem.ToString() + " ASC";
                dataGridView1.DataSource = DV;
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            ApplyFilter(TextBox.Text);
        }
      private void  OpenAddOrUpdatePersonForm(int ID)
        {
            addorUpdateperson = new AddOrUpdatePersonForm(ID);
            addorUpdateperson.ShowDialog();
            _LoadPeopleData();

        }
       

        private void ADDperson_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dataGridView1.CurrentRow.Cells["Person ID"].Value;
            try
            {
                OpenAddOrUpdatePersonForm(PersonID);
            }
            catch (Exception ex)
            {
                {
                    //will add soon
                }
            }
        }

        private void AddPersonButton_Click(object sender, EventArgs e)
        {
            
            OpenAddOrUpdatePersonForm(-1);
        }

        private void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm PD = new PersonDetailsForm((int)dataGridView1.CurrentRow.Cells
                ["Person ID"].Value);
            PD.ShowDialog();
            _LoadPeopleData();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        if(    MessageBox.Show("Are you sure you want to Delete This Person?", "Delete Person",MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)== DialogResult.Yes)
            {
               
                  if(  clsPerson.DeletePerson((int)dataGridView1.CurrentRow.Cells["Person ID"].Value))
                { 
                
                    MessageBox.Show("Person deleted successfully.", "Deleted", MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
               "Failed to delete the person",
               "Error",
               MessageBoxButtons.OK,
               MessageBoxIcon.Error);
                }
                _LoadPeopleData();
            }
        }
    }
}