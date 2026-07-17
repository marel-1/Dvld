using Business_Layer;
using DVLD_Project.Driver.Forms;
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

namespace DVLD_Project.DetainedLicense
{
    public partial class MangeDetainLicenseForm : Form
    {
        private static DataTable dt;
        private DataView DV;
        public MangeDetainLicenseForm()
        {
           
            InitializeComponent();
            _LoadData();
        }
        private void _LoadData()
        {
            dt = clsDetainedLicense.GetAllDetainedLicenses();

            dataGridView1.DataSource = dt;
            txtRecords.Text = dt.Rows.Count.ToString();
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(TextBox.Text.Trim());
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
        private void _RefreshData()
        {
            TextBox.Text = "";
            ComboBox.SelectedIndex = 0;
            _LoadData();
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
            if (ComboBox.Text == "Is Released")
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

        private void cbIsactive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterByActiveStatus();
        }

        private void ReleaseButton_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm form = new ReleaseDetainedLicenseForm();
            form.Size = new Size(1305, 790);
            form.ShowDialog();
            _RefreshData();
        }

        private void DetainButton_Click(object sender, EventArgs e)
        {
            DetainLicenseForm form = new DetainLicenseForm();
            form.Size = new Size(1305, 790);
            form.ShowDialog();
            _RefreshData();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonDetailsForm form = new PersonDetailsForm(dataGridView1.CurrentRow.Cells
                ["N.No"].Value.ToString());
              
          form.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID =
              (int)dataGridView1.CurrentRow.Cells["L.ID"].Value;
            DriverLicenseinfoForm form = new DriverLicenseinfoForm(LicenseID);
            form.Size = new Size(923, 735);
            form.ShowDialog();
            _RefreshData();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsPerson.FindPersonByNationalNo(dataGridView1.CurrentRow.Cells
                ["N.No"].Value.ToString()).ID;
            LicenseHistoryForm form = new LicenseHistoryForm(PersonID);
            form.Size = new Size(1400, 1009);
            form.ShowDialog();
            _RefreshData();
        }

        private void releaseDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm form = new ReleaseDetainedLicenseForm((int)dataGridView1.CurrentRow.Cells["L.ID"].Value);
            form.Size = new Size(1305, 790);
            form.ShowDialog();
            _RefreshData();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicensesToolStripMenuItem.Enabled = !(bool)dataGridView1.CurrentRow.Cells["Is Released"].Value;
                
        }
    }
}
