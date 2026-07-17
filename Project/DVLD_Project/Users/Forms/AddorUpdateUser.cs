using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Users.Forms
{
    public partial class AddorUpdateUserForm : Form
    {
        public AddorUpdateUserForm(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }
        int _ID = -1;
        enum _Mode { Add = 0, Update = 1 }
        private _Mode Mode;
        private Business_Layer.clsUser _User;
       private bool _IsPersonUser()
        {
            return Business_Layer.clsUser.IsUserExist(personInfoWithFilter.PersonID);
        }
        public bool personNotSet()
        {
            return personInfoWithFilter.personNotSet();
        }

        private void _ChangeFormNameandTitle()
        {
            if (Mode == _Mode.Add)
            {
                this.Text = "Add New User";
                Title.Text = "Add New user";
            }
            else if (Mode == _Mode.Update)
            {
                this.Text = "Update User";
                Title.Text = "Update User";
            }
        }
        private void _DisableFilter()
        {
            personInfoWithFilter.FilterEnabled = false;
        }
        private void  _Loaddata(int ID)
        {
            if (ID == -1)
            {
                Mode = _Mode.Add;
                _User = new clsUser();
                _ChangeFormNameandTitle();
                return ;


            }
            else
            {
                Mode = _Mode.Update;
                _User = clsUser.FindUser(ID);
                if (_User == null)
                {
                    MessageBox.Show("User could not be found in the system.",
    "Not Found",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
                    this.Close();
                    return ;
                }
                _ChangeFormNameandTitle();
                _DisableFilter();
                personInfoWithFilter.LoadPersonInfo(this, _User.PersonID);
                UserIDtxt.Text = _User.UserID.ToString();
                TextUserName.Text = _User.UserName;
                TextPassword.Text= _User.Password;
                TextconfirmPassword.Text = _User.Password;
                chIsActive.Checked= _User.IsActive;
                return ;


            }

        }
        private bool _ValidatePersonSelection()
        {
            if (personNotSet())
            {
                MessageBox.Show("Please choose a person before continuing.",
       "Missing Information",
       MessageBoxButtons.OK,
       MessageBoxIcon.Warning);
                return false;
            }
            if (_IsPersonUser()&&Mode==_Mode.Add)
            {
                MessageBox.Show("This person cannot be selected because they are already assigned to a user.",
        "Selection Blocked",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);
                return false;
            }
            if (!clsPerson.IsPersonExist(personInfoWithFilter.PersonID))
            {
                MessageBox.Show("Person not found in the system.",
        "Not Found",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void NextButton_Click(object sender, EventArgs e)
        {
            if (!_ValidatePersonSelection())
                return;


            tabControl.SelectedIndex = 1;
        }

        private void TextUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TextUserName.Text))
            {
                e.Cancel = true;
                TextUserName.Focus();
                errorProvider.SetError(TextUserName, "Please enter a username.");
                SaveButton.Enabled = false;
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextUserName, string.Empty);
                SaveButton.Enabled = true;
            }
        }

        private void TextPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TextPassword.Text))
            {
                e.Cancel = true;
                errorProvider.SetError(TextPassword, "Password is required.");
                SaveButton.Enabled = false;
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider.SetError(TextPassword, string.Empty);
                SaveButton.Enabled = true;

            }
            _ValidatePasswordMatch();
        }
        private void _ValidatePasswordMatch()
        {
            if (TextconfirmPassword.Text.Trim() != TextPassword.Text.Trim())
            {
                errorProvider.SetError(TextconfirmPassword, "Passwords do not match.");
                SaveButton.Enabled = false;
                chIsActive.Enabled = false;
            }
            else if(TextconfirmPassword.Text.Trim() == TextPassword.Text.Trim()) 
            {
                errorProvider.SetError(TextconfirmPassword, string.Empty);
                SaveButton.Enabled = true;
                chIsActive.Enabled = true;

            }
        }
        private bool _AreAllInputsValid()
        {
            return
                !string.IsNullOrWhiteSpace(TextUserName.Text) ||
                !string.IsNullOrWhiteSpace(TextPassword.Text) ||
              ! string.IsNullOrWhiteSpace( TextconfirmPassword.Text.Trim()) ||
             ! string.IsNullOrWhiteSpace( TextPassword.Text.Trim());
        }
        private void TextconfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            _ValidatePasswordMatch();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            

            if (!_AreAllInputsValid())
            {
                MessageBox.Show("Please fill all fields correctly before continuing.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (!_ValidatePersonSelection())
                return;
            _User.IsActive= chIsActive.Checked;
            _User.PersonID = personInfoWithFilter.PersonID;
            _User.UserName= TextUserName.Text.Trim();
            _User.Password= TextPassword.Text.Trim();
            if (_User.Save())
            {
                MessageBox.Show("User saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UserIDtxt.Text = _User.UserID.ToString();
                Mode = _Mode.Update;
                _DisableFilter();
                _ChangeFormNameandTitle();
            }else
            {
                MessageBox.Show("Failed to save the user. Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddorUpdateUserForm_Load(object sender, EventArgs e)
        {
            _Loaddata(_ID);
        }
    }
}
