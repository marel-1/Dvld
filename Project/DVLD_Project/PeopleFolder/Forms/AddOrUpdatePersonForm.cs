using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Remoting.Messaging;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TheArtOfDevHtmlRenderer.Adapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.IO;
namespace DVLD_Project
{
    public partial class AddOrUpdatePersonForm : Form
    {
        
        public delegate void DataBackEventHandler(object sender, int PersonID);

        
        public event DataBackEventHandler DataBack;

        enum _Mode { Add=0, Update=1}
         private _Mode Mode;
        
        
        private int _ID=-1;
        private Business_Layer.clsPerson   _Person;
        
        public AddOrUpdatePersonForm(int ID)
        {
            _ID = ID;
            InitializeComponent();
            _ResetDefualt();
        

        }
        private void _ResetDefualt()
        {
            
            _AddCountriesinComboBox();
            TPDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            TPDateOfBirth.MinDate= DateTime.Now.AddYears(-85);
            TPDateOfBirth.Value = TPDateOfBirth.MaxDate;
            cbCountries.SelectedIndex = cbCountries.FindString("USA");

        }

      
       private void _AddCountriesinComboBox()
        {
            DataTable Countries = Business_Layer.clsCountry.GetAllCountries();
            foreach (  DataRow Row in Countries.Rows)
            {
                cbCountries.Items.Add(Row["CountryName"]);
            }
            cbCountries.SelectedIndex = 0;
        }
       private void _ChangePersonIDlabel()
        {
            PersonID.Text = _ID.ToString();
        }
        private bool ChechkNationalno(string NO)
        {
            if (_Person.Nationalno != "" && _Person.Nationalno == NO)
                return false;
           return (clsPerson.IsPersonExist(NO));
        }
       private void _checkID()
        {
          if(_ID==-1)
            {
                _Person = new clsPerson();
              
                
               Mode= _Mode.Add;
                _ChangeFormNameandTitle();

            }
            else
            {
                _ChangePersonIDlabel();
                Mode = _Mode.Update;
                _ChangeFormNameandTitle();
                _LoadData();


            }     
        }
        private void _LoadData()
        {
            _ChangePersonIDlabel();
            _Person = Business_Layer.clsPerson.FindPersonByID(_ID);
            if(_Person == null)
{
                MessageBox.Show("This person no longer exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            TextFirstName.Text = _Person.FirstName;
            TextSecondName.Text = _Person.SecondName;
            TextThirdName.Text = _Person.ThirdName;
            TextLastName.Text= _Person.LastName;
            cbCountries.SelectedIndex = cbCountries.FindString(_Person.Country.CountryName);
            TextNationalNo.Text = _Person.Nationalno;
            TextEmail.Text = _Person.Email;
            TextPhone.Text= _Person.Phone;
            TextAddress.Text= _Person.Address;
           
            if (_Person.Gendor == 0)
            {
                rbmale.Checked = true;
            }else if(_Person.Gendor ==1)
            {
                rbFemale.Checked = true;
            }
            bool hasImage = _ChangeImage(_Person.Image);
            _DeleteButtonvisibility(hasImage);
            TPDateOfBirth.Value = _Person.DateOfBirth;


        }
        private void _SelectImage()
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Title = "Select an image";
            openFileDialog1.Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
            openFileDialog1.FilterIndex = 0;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
             bool hasImage  = _ChangeImage(@openFileDialog1.FileName);
               
               _DeleteButtonvisibility(hasImage);

            }
        }
      public bool _ChangeImage( string image)
        {
            if (image == "")
            {
                return false;
            }
            try
            {


                pictureBox1.ImageLocation = image;
               

                return true;

               
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Wrong Image File"+ex, "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
            }
        }
       
        private void _ChangeFormNameandTitle()
        {
            if (Mode == _Mode.Add)
            {
                this.Text = "Add New Person";
                Title.Text= "Add New Person";
            } else if(Mode == _Mode.Update)
            {
                this.Text = "Update Person";
                Title.Text= "Update Person";
            }
        }
        private void _DeleteButtonvisibility(bool visibility)
        {
            DeleteButton.Visible= visibility;
        }

        private void guna2TextBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            // only allow Digits
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            _SelectImage();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            _DeleteButtonvisibility(false);
            pictureBox1.Image = Properties.Resources.pT7K76y8c;
            pictureBox1.ImageLocation = null;


        }
        private void HandleNationalNoValidation(bool isInvalid,string errorMessage, CancelEventArgs e)
        {
            if (isInvalid)
            {
                e.Cancel = true;
                TextNationalNo.Focus();
                errorProvider1.SetError(TextNationalNo,errorMessage );

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TextNationalNo, "");


            }
        }
        private void TextNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TextNationalNo.Text))
            {
                HandleNationalNoValidation(true, "Please enter a valid National Number.", e);
            }
            else
            {
                bool isNationalNoInUse = ChechkNationalno(TextNationalNo.Text.Trim());
                HandleNationalNoValidation(isNationalNoInUse, "National Number is already in use.", e);
            }

        }
        
        bool _IsValidEmail()
        {
            if (TextEmail.Text == "")
                return true;
            
            string pattern = @"^[a-zA-Z0-9]+([._%+-]?[a-zA-Z0-9]+)*@[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)+$";
            return (Regex.IsMatch(TextEmail.Text, pattern));

        }
        bool _HasImage()
        {
            return (pictureBox1.ImageLocation != null);
        }
        private void TextEmail_Validating(object sender, CancelEventArgs e)
        {







            if (_IsValidEmail ())
            {
                e.Cancel = false;
                errorProvider1.SetError(TextEmail, "");
            }
            else
            {
                e.Cancel = true;
                TextEmail.Focus();
                errorProvider1.SetError(TextEmail, "Enter your email address in the format: someone@example.com");
            }
        }
        private void _Save()
        {
            if (!ValidateChildren())
                return;
            _Person.FirstName = TextFirstName.Text.Trim();
            _Person.SecondName = TextSecondName.Text.Trim();
            _Person.ThirdName = TextThirdName.Text.Trim();
            _Person.LastName = TextLastName.Text.Trim();
            _Person.Nationalno = TextNationalNo.Text.Trim();
            _Person.Nationality = clsCountry.FindCountryByCountryName(cbCountries.Text).CountryID;


            if (_HasImage())
            {

                _Handelimage();
                
               



               
            }
            else
            {
                if (_Person.Image != "")
                {
                    try
                    {





                        File.Delete(@_Person.Image.Trim());
                    }
                    catch
                    {
                        MessageBox.Show("Couldn't Delete Person Image","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

                    }

                }
                _Person.Image = "";
            }
                _Person.Address = TextAddress.Text.Trim();
                _Person.Email = TextEmail.Text.Trim();
                _Person.Phone = TextPhone.Text.Trim();


                if (rbmale.Checked)
                {
                    _Person.Gendor = 0;
                }
                else if (rbFemale.Checked)
                {
                    _Person.Gendor = 1;
                }

                _Person.DateOfBirth = TPDateOfBirth.Value;
                bool saveSuccess = _Person.Save();

                if (saveSuccess)
                {
                    _ID = _Person.ID;
                    Mode = _Mode.Update;
                    _ChangeFormNameandTitle();
                    _ChangePersonIDlabel();
                   MessageBox.Show("Person saved successfully!");
                DataBack?.Invoke(this, _Person.ID);

            }
            else
                {
                    MessageBox.Show("Failed to save person. Please check your inputs and try again.", "Error"
                        , MessageBoxButtons.OK);
                }
            }
        
        private bool _Handelimage()
        {

            if(_Person.Image!=pictureBox1.ImageLocation)
            {
                if (_Person.Image != "")
                {


                    try
                    {
                        File.Delete(@_Person.Image.Trim());
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("Couldn't Delete Person Image", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
             
                    string SourceImageFile = pictureBox1.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder( ref SourceImageFile))
                    {
                        _Person.Image = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Errror Copying Image File","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }



                    }


            return true;




                }
          





       
        private void _ValidateField(Guna.UI2.WinForms.Guna2TextBox textBox, ErrorProvider errorProvider, string errorMessage, 
            CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                e.Cancel = true;
                textBox.Focus();
                errorProvider.SetError(textBox, errorMessage);
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(textBox, string.Empty);
            }
        }
        private void TextEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar)) //to ignore Space
            {
                e.Handled = true; 
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            _Save();
        }

        private void TextFirstName_Validating(object sender, CancelEventArgs e)
        {
            _ValidateField(TextFirstName, errorProvider1, "Enter First name", e);
                    }

        private void TextSecondName_Validating(object sender, CancelEventArgs e)

        {
            _ValidateField(TextSecondName, errorProvider1, "Enter  Second name", e);
                    }

        private void TextLastName_Validating(object sender, CancelEventArgs e)
        {
           _ValidateField(TextLastName, errorProvider1, "Enter  Last name", e);
                    }

        

        private void TextPhone_Validating(object sender, CancelEventArgs e)
        {
            _ValidateField(TextPhone, errorProvider1, "Enter Phone Number", e);
        }

        private void TextAddress_Validating(object sender, CancelEventArgs e)
        {
            _ValidateField(TextAddress, errorProvider1, "Enter Address", e);
        }

        private void AddOrUpdatePersonForm_Load(object sender, EventArgs e)
        {
            _checkID();
        }
    }
}