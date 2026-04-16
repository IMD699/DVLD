using DVLD.People;
using PeopleBusinessLayer;
using PeopleBusinessLayer.DetainedLicensesBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class DrivingLicenseInfo : UserControl
    {
        public int _ID = 0;
        clsLicense License = new clsLicense();
        clsPeople Person = new clsPeople();
        clsDriver Driver = new clsDriver();
        public static int ID = 0;
        public DrivingLicenseInfo()
        {
            InitializeComponent();
        }
        public static void iD(int id = 0)
        {
            ID = id;
        }
        private void DrivingLicenseInfo_Load(object sender, EventArgs e)
        {
           
            if (ID != 0)
            {

                _ID = ID;
                License = clsLicense.FindbyID(_ID);
                if (_ID != 0 && License != null)
                {
                    gbFilter.Enabled = false;
                    Person = clsPeople.Find(clsApplication.GetPersonID(License.LicenseID));
                    Driver = clsDriver.Find(Person.PersonID);
                    lbClass.Text = clsLocalDrivingLicenseApplication.LicenseClassTitle(License.LicenseClass);
                    lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
                    lbDriverID.Text = Driver.DriverID.ToString();
                    lbExpritionDate.Text = License.ExpirationDate.ToShortDateString();
                    if (Person.Gendor == 0)
                    {
                        lbGender.Text = "Male";
                    }
                    else
                    {
                        lbGender.Text = "Female";
                    }
                    if (License.IsActive)
                    {
                        lbIsAvtive.Text = "Yes";
                    }
                    else
                    {
                        lbIsAvtive.Text = "No";
                    }
                    lbIssueDate.Text = License.IssueDate.ToShortDateString();
                    if (License.IssueReason == 1)
                    {
                        lbIssueReson.Text = "First Time";
                    }
                    else if (License.IssueReason == 2)
                    {
                        lbIssueReson.Text = "Renew";
                    }
                    else if (License.IssueReason == 3)
                    {
                        lbIssueReson.Text = "Replacement for Damaged";
                    }
                    else
                    {
                        lbIssueReson.Text = "Replacement for Lost";
                    }
                    if (clsDetainedLicense.isDetainedLicenseExist(License.LicenseID))
                    {
                        lbIsDetained.Text = "Yes";
                    }
                    else
                    {
                        lbIsDetained.Text = "No";
                    }
                    lbLicenseID.Text = License.LicenseID.ToString();
                    lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
                    lbNationalID.Text = Person.NationalNo.ToString();
                    lbNotes.Text = License.Notes.ToString();
                    pbPerson.ImageLocation = Person.ImagePath;
                }
            }
            else if (_ID == 0)
            {
                gbFilter.Enabled = true;
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _ID = int.Parse(tbLicenseID.Text);
            ID = _ID;
            License = clsLicense.FindbyID(_ID);
            if (_ID != 0 && License != null)
            {

                Person = clsPeople.Find(clsApplication.GetPersonID(License.LicenseID));
                Driver = clsDriver.Find(Person.PersonID);
                lbClass.Text = clsLocalDrivingLicenseApplication.LicenseClassTitle(License.LicenseClass);
                lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
                lbDriverID.Text = Driver.DriverID.ToString();
                lbExpritionDate.Text = License.ExpirationDate.ToShortDateString();
                if (Person.Gendor == 0)
                {
                    lbGender.Text = "Male";
                }
                else
                {
                    lbGender.Text = "Female";
                }
                if (License.IsActive)
                {
                    lbIsAvtive.Text = "Yes";
                }
                else
                {
                    lbIsAvtive.Text = "No";
                }
                lbIssueDate.Text = License.IssueDate.ToShortDateString();
                if (License.IssueReason == 1)
                {
                    lbIssueReson.Text = "First Time";
                }
                else if (License.IssueReason == 2)
                {
                    lbIssueReson.Text = "Renew";
                }
                else if (License.IssueReason == 3)
                {
                    lbIssueReson.Text = "Replacement for Damaged";
                }
                else
                {
                    lbIssueReson.Text = "Replacement for Lost";
                }
                if (clsDetainedLicense.isDetainedLicenseExist(License.LicenseID))
                {
                    lbIsDetained.Text = "Yes";
                }
                else
                {
                    lbIsDetained.Text = "No";
                }
                lbLicenseID.Text = License.LicenseID.ToString();
                lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
                lbNationalID.Text = Person.NationalNo.ToString();
                lbNotes.Text = License.Notes.ToString();
                pbPerson.ImageLocation = Person.ImagePath;
            }
            else
            {
                MessageBox.Show("Couldnt find LicenseID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gbFilter_Enter(object sender, EventArgs e)
        {

        }
    }
}
