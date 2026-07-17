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

namespace DVLD_Project
{
    public partial class PersonInfoWithFilter : UserControl
    {
        public PersonInfoWithFilter()
        {
            InitializeComponent();
        }
        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int PersonID)
        {
            Action <int> Handler= OnPersonSelected;
            if (Handler != null)
                Handler(PersonID);



        }
public bool personNotSet()
        {
            return personInfoControl.personNotSet();
        }
        private bool _ShowAddPerson=true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson= value;
                AddPersonButton.Visible = _ShowAddPerson;
            }
            

        }
        private bool _FilterEnabled = true;
       public bool FilterEnabled { set {
                _FilterEnabled = value;
                FilterBox.Visible = _FilterEnabled;
                FilterLabel.Visible= _FilterEnabled;
                FilterTextBox.Visible= _FilterEnabled;
                SearchButton.Visible= _FilterEnabled;
                AddPersonButton.Visible= _FilterEnabled;
      } get {  return _FilterEnabled; }  }
        private int _PersonID;
        public int PersonID
        {
            get { return personInfoControl.PersonID; }
            
        }
       public clsPerson SelectedPersonInfo { get { return personInfoControl.PersonInfo; } }
        public void LoadPersonInfo(object sender, int personID)
        {
            FilterBox.SelectedIndex = 0;
            FilterTextBox.Text = Convert.ToString(personID);
            FindNow();
        }
        private void FindNow()
        {
            switch (FilterBox.Text) {

                case "Person ID":
                    {
                        int.TryParse(FilterTextBox.Text, out int id);
                        personInfoControl.LoadPersonInfo(id);
                        break;
                    }
                case "National No":
                    {


                        personInfoControl.LoadPersonInfo(FilterTextBox.Text);
                        break;

                    }



            }


            if (OnPersonSelected != null && FilterEnabled)
                PersonSelected(this.PersonID);




        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (FilterBox.Text != "")
                FindNow();
        }

        private void AddPersonButton_Click(object sender, EventArgs e)
        {
            AddOrUpdatePersonForm updatePerson = new AddOrUpdatePersonForm(-1);
            updatePerson.DataBack += LoadPersonInfo;
            updatePerson.ShowDialog();
            
        }

        private void FilterTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterBox.Text == "Person ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);








            }

        }
    }
}
