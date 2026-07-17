using Business_Layer;
using DVLD_Project.Applicationtype.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Application.Forms
{
    public partial class MangeApplicationtypesform : Form
    {
        DataTable dt;
        public MangeApplicationtypesform()
        {
            InitializeComponent();
            _LoadData();
        }
        private void _LoadData()
        {
            dt = clsApplicationtype.GetAllApplicationTypes();
            dataGridView.DataSource = dt;
            txtRecords.Text= dt.Rows.Count.ToString();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
             UpdateApplictaiontypeform form = new UpdateApplictaiontypeform((int)dataGridView.CurrentRow.
            Cells["ID"].
              Value);


           

                form.ShowDialog();
               _LoadData();

        }
    }
}
