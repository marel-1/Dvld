using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters;

namespace DVLD_Project
{
    public partial class PersonInfoControl : UserControl
    {
      private  Business_Layer.clsPerson _Person;
        
        public int PersonID { get { return _Person.ID; }  }
        public Business_Layer.clsPerson PersonInfo { get { return _Person; } }

        public PersonInfoControl()
        {
            InitializeComponent();
           
        }
      public  bool LoadPersonInfo(int ID)
        {
            _Person = clsPerson.FindPersonByID(ID);
            if (_Person == null)
            {
                MessageBox.Show("This person no longer exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            _LoadData();
            return true;
        }

        public bool LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.FindPersonByNationalNo(NationalNo);
            if (_Person == null)
            {
                MessageBox.Show("This person no longer exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            _LoadData();
            return true;
        }

       

        private bool _LoadData( )
        {
        
           
            
            
            TextName.Text = _Person.FirstName + ' ' + _Person.SecondName + " ";
            if (_Person.ThirdName != "")
            {
                TextName.Text+=_Person.ThirdName+" ";

            }
           
            TextPersonID.Text = _Person.ID.ToString();
            TextName.Text += _Person.LastName;

           TextCountry.Text = _Person.Country.CountryName;
            TextNationalNo.Text = _Person.Nationalno;
            TextEmail.Text = _Person.Email;
            TextPhone.Text = _Person.Phone;
            TextAddress.Text = _Person.Address;

            if (_Person.Gendor == 0)
            {
                TextGendor.Text = "Male";
            }
            else if (_Person.Gendor == 1)
            {
                TextGendor.Text = "Female";
            }
            if (_Person.Image != "")
            {
                try
                {


                    pictureBox1.ImageLocation =_Person.Image;
                                    


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Wrong Image File" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 
                }
            }
            else
            {
               pictureBox1.Image = Properties.Resources.pT7K76y8c;
            }
            TextDateOfBirth.Text = _Person.DateOfBirth.ToString();

            return true;
        }
        public bool personNotSet()
        {
            return _Person == null;
        }


        private void linkLabel1_Click(object sender, EventArgs e)
        {
            if (personNotSet())
                return;
                AddOrUpdatePersonForm addOrUpdatePersonForm = new AddOrUpdatePersonForm(PersonID);
                addOrUpdatePersonForm.ShowDialog();
            LoadPersonInfo(_Person.ID);




        }
    }
}
