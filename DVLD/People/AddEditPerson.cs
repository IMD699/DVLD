using System;
using System.Data;
using System.Windows.Forms;
using DVLD.People;

namespace DVLD
{
    public partial class AddEditPerson : UserControl
    {
       
        public AddEditPerson()
        {
            InitializeComponent();
        }
        public static int _ID;

        public static bool _ShowMode = false;
        private void AddNewPerson_Load(object sender, EventArgs e)
        {

            _SetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
          
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public static void ID( int id = -1, bool ShowMode = false)
        {
            _ID = id;
            
            _ShowMode = ShowMode;
        }
        public void AreControlsFilled(Control ctrl)
        {

            if (ctrl is TextBox txt)
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                    ep.SetError(ctrl, "Fill it");
                else

                    ep.Clear();

            }




        }

        private void _SetForm()
        {
            pbPerson.ImageLocation = @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\MalePerson.png";
            DataTable dtCountries = clsCountry.GetAllCountries();
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            foreach (DataRow row in dtCountries.Rows)
            {

                cbCountries.Items.Add(row["CountryName"]);

            }
            cbCountries.SelectedIndex = 149;
            if (_ID != -1)
            {
                lbPhoto.Visible = false;
                lbAddNew.Text = "Update Person";
                _FillForm();
            }
            else if (_ID == -1)
            {
                lbAddNew.Text = "Add New Person";
            }


        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (CheckControls())
            {
                clsPeople Person = new clsPeople();
                if (_ID == -1)
                {

                    PerformPerson(Person);
                }
                else
                {
                    
                    Person = clsPeople.Find(_ID);
                    PerformPerson(Person);
                }
                if (Person.Save())
                {
                    MessageBox.Show("Person Added/Edited Successfully", "OK");
                    lbIDNum.Text = Person.PersonID.ToString();
                }
                else
                {
                    MessageBox.Show("Error Adding/Editing Person", "Error");
                }
            }
            else
            {
                MessageBox.Show("You have to fill all the Requaired Controls", "Error");
            }

        }
        public void PerformPerson(clsPeople Person)
        {

            Person.FirstName = tbFirstName.Text;
            Person.SecondName = tbSecondName.Text;
            Person.ThirdName = tbThirdName.Text;
            Person.LastName = tbLastName.Text;
            Person.Email = tbEmail.Text;
            Person.Phone = tbPhone.Text;
            Person.Address = tbAddress.Text;
            Person.NationalityCountryID = cbCountries.SelectedIndex + 1;
            Person.ImagePath = pbPerson.ImageLocation;
            Person.DateOfBirth = dtpDateOfBirth.Value;
            Person.Gendor = 0;
            Person.NationalNo = tbNationalNum.Text;
            if (rbFemale.Checked)
            {
                Person.Gendor = 1;
            }
            else if (rbMale.Checked)
            {
                Person.Gendor = 0;
            }
            int CountryNumber = cbCountries.SelectedIndex;


        }

        private void _FillForm()
        {
            if (clsPeople.isPeopleExist(_ID))
            {
                clsPeople Person = clsPeople.Find(_ID);
                tbAddress.Text = Person.Address;
                tbEmail.Text = Person.Email;
                tbFirstName.Text = Person.FirstName;
                tbLastName.Text = Person.LastName;
                tbPhone.Text = Person.Phone;
                tbSecondName.Text = Person.SecondName;
                tbThirdName.Text = Person.ThirdName;
                tbNationalNum.Text = Person.NationalNo;
                cbCountries.SelectedIndex = Person.NationalityCountryID - 1;
                pbPerson.ImageLocation = Person.ImagePath;
                dtpDateOfBirth.Value = Person.DateOfBirth;
                lbIDNum.Text = Person.PersonID.ToString();
            }
        }
        private void lbPhoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            OpenFileDialog fileDialog = new OpenFileDialog();

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                pbPerson.ImageLocation = fileDialog.FileName;
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (rbFemale.Checked)
            {
                pbPerson.ImageLocation = $@"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\FemalePerson.png";
            }
            else
            {
                pbPerson.ImageLocation = @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\MalePerson.png";
            }
        }

        private void dtpDateOfBirth_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tbFirstName_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbFirstName);
        }

        private void tbSecondName_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbSecondName);
        }

        private void tbLastName_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbLastName);
        }

        private void tbNationalNum_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbNationalNum);
        }

        private void tbPhone_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbPhone);
        }

        private void tbAddress_MouseLeave(object sender, EventArgs e)
        {
            AreControlsFilled(tbAddress);
        }

        public bool CheckControls()
        {
            if (string.IsNullOrWhiteSpace(tbAddress.Text) || string.IsNullOrWhiteSpace(tbFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbSecondName.Text) || string.IsNullOrWhiteSpace(tbLastName.Text) || string.IsNullOrWhiteSpace(tbNationalNum.Text)
                || string.IsNullOrWhiteSpace(tbPhone.Text))
                return false;
            else
            {
                return true;
            }
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPerson.ImageLocation == @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\FemalePerson.png")

                pbPerson.ImageLocation = @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\MalePerson.png";
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPerson.ImageLocation == @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\MalePerson.png")
                pbPerson.ImageLocation = @"C:\Users\DELL\source\repos\WindowsFormsApp3\Images\FemalePerson.png";
        }
    }
}
