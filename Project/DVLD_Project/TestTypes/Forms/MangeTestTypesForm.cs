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

namespace DVLD_Project.TestTypes.Forms
{
    public partial class MangeTestTypesForm : Form
    {
        public MangeTestTypesForm()
        {
            InitializeComponent();
            _LoadData();
         
        }
      private  DataTable dt;
        private void _LoadData()
        {
            dt = clsTestType.GetAllTestTypes();
            dataGridView.DataSource = dt;
            txtRecords.Text = dt.Rows.Count.ToString();
        }
        private void _SetDataGridViewColumnWidths()
        {
            if (dt == null || dataGridView.Columns.Count<4)
                return;
            dataGridView.Columns[0].Width = 120;


            dataGridView.Columns[1].Width = 200;


            dataGridView.Columns[2].Width = 400;

            dataGridView.Columns[3].Width = 100;

        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateTestTypeForm form = new UpdateTestTypeForm((int)dataGridView.CurrentRow.
            Cells["ID"].
              Value);
            form.ShowDialog();
            _LoadData();
        }

        private void MangeTestTypesForm_Load(object sender, EventArgs e)
        {
            _SetDataGridViewColumnWidths();
        }
    }
}
