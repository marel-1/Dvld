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
    public partial class PersonDetailsForm : Form
    {
        public PersonDetailsForm(int ID)
        {
            InitializeComponent();

            if (!personInfoControl.LoadPersonInfo(ID))
            {
                this.Close();


            }
        }
        public PersonDetailsForm(string NationalNO)
        {
            InitializeComponent();

            if (!personInfoControl.LoadPersonInfo(NationalNO))
            {
                this.Close();


            }
        }
    }
}