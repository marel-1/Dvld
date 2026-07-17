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
    public partial class FindPersonForm : Form
    {
        public delegate void DataBackEventHundeler(object sender, int PersonID);
        public event DataBackEventHundeler DataBack;
        public FindPersonForm()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke(this, personInfoWithFilter.PersonID);
        }
    }
}
