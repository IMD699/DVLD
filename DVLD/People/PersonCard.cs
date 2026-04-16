using System;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class PersonCard : UserControl
    {
        public static int _ID = 0;
        public PersonCard()
        {
            InitializeComponent();

        }
        public static void ID(int id = 0)
        {
            _ID = id;
        }
        private void pbSearch_Click(object sender, EventArgs e)
        {
            if (_ID == 0)
            {
                clsPeople Person = new clsPeople();
                if (cbFilter.SelectedIndex == 1 && !string.IsNullOrWhiteSpace(tbFilter.Text))
                {
                    Person = clsPeople.Find(int.Parse(tbFilter.Text.ToString()));
                }
                else if (cbFilter.SelectedIndex == 0 && !string.IsNullOrWhiteSpace(tbFilter.Text))
                {
                    Person = clsPeople.Find(tbFilter.Text.ToString());
                }

                if (Person != null)
                {
                    FillInfo(Person);

                }
                else
                {
                    MessageBox.Show("Person Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Clearinfo();
                }
            }
            else if (!string.IsNullOrWhiteSpace(tbFilter.Text))
            {

            }


        }

        private void Clearinfo()
        {
            lbPersonID.Text = "-";
            lbPhone.Text = "-";
            lbName.Text = "-";
            lbGender.Text = "-";
            lbDateOfBirth.Text = "-";
            lbAddress.Text = "-";
            lbEmail.Text = "-";
            lbNationalNo.Text = "-";
            lbCountry.Text = "-";
            pbPersonImage.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\SearchPerson.png";
            _ID = 0;
        }
        private void FillInfo(clsPeople Person)
        {
            lbPersonID.Text = Person.PersonID.ToString();
            lbPhone.Text = Person.Phone;
            lbEmail.Text = Person.Email;
            lbNationalNo.Text = Person.NationalNo.ToString();
            lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
            clsCountry Country = clsCountry.Find(Person.NationalityCountryID);
            lbCountry.Text = Country.CountryName;
            lbAddress.Text = Person.Address.ToString();
            if (Person.Gendor == 0)
            {
                lbGender.Text = "Male";
            }
            else
            {
                lbGender.Text = "Female";
            }
            lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
            pbPersonImage.ImageLocation = Person.ImagePath;
            _ID = int.Parse(lbPersonID.Text);
        }

        private void gbFilter_Enter(object sender, EventArgs e)
        {

        }

        private void lbEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lbPersonID.Text != "-")
            {
                Form form = new AddEditersonForm(int.Parse(lbPersonID.Text.ToString()));
                form.ShowDialog();
            }
        }

        private void pbAddNewPerson_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditersonForm();
            frm.ShowDialog();
        }

        private void gbPersonInfo_Enter(object sender, EventArgs e)
        {

        }

        private void PersonCard_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 1;
            pbPersonImage.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\SearchPerson.png";
            if (_ID != 0)
            {
                clsPeople Person = clsPeople.Find(_ID);
                FillInfo(Person);
                tbFilter.Text = _ID.ToString();
                gbFilter.Enabled = false;
            }
        }
    }
}
