using Business_Layer;
using DVLD_Project.License.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Driver.Forms
{
    public partial class ListDrivers : Form
    {
        private DataTable DT;
        private DataView DV;
        public ListDrivers()
        {
            InitializeComponent();
        }
        private void _LoadData()
        {
            DT = clsDriver.GetAllDrivers();
            Datagridview.DataSource = DT;
            txtRecords.Text = Datagridview.Rows.Count.ToString();


        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter(TextBox.Text.Trim());
        }
             private void _ApplyFilter(string SearchText)
        {
            string f = "";
            DV = new DataView(DT);







            if (SearchText != "")
            {





                f = "CONVERT([" + ComboBox.SelectedItem.ToString() + "], 'System.String') LIKE '%" + SearchText + "%'";



                DV.RowFilter = f;
                Datagridview.DataSource = DV;
            }

            else
            {
               
                    DV.Sort = ComboBox.SelectedItem.ToString() + " ASC";
                Datagridview.DataSource = DV;
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ApplyFilter(TextBox.Text.Trim());
        }

        private void ListDrivers_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm PD = new PersonDetailsForm((int)Datagridview.CurrentRow.Cells
               ["Person ID"].Value);
            PD.ShowDialog();
           
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LicenseHistoryForm form = new LicenseHistoryForm((int)Datagridview.CurrentRow.Cells
               ["Person ID"].Value);
            form.Size = new Size(1400, 1009);
            form.ShowDialog();
        }
    }
    }

