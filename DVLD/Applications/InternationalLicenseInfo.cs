using DVLD.People;
using PeopleBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class InternationalLicenseInfo : Form
    {
        clsPeople Person = new clsPeople();
        clsApplication App = new clsApplication();
        clsDriver Driver = new clsDriver();
        clsInternationalLicense internationalLicense = new clsInternationalLicense();
        public InternationalLicenseInfo(int ApplicationID)
        {
            App = clsApplication.Find(ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            Driver = clsDriver.Find(Person.PersonID);
            internationalLicense = clsInternationalLicense.FindByApplicationID(ApplicationID);
            InitializeComponent();
        }

        private void InternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
            lbDriverID.Text = Driver.DriverID.ToString();
            lbExpritionDate.Text = internationalLicense.ExpirationDate.ToShortDateString();
            if (Person.Gendor == 0)
            {
                lbGender.Text = "Male";
            }
            else
            {
                lbGender.Text = "Female";
            }
            if (internationalLicense.IsActive)
            {
                lbIsAvtive.Text = "Yes";
            }
            else
            {
                lbIsAvtive.Text = "No";
            }
            lbIssueDate.Text = internationalLicense.IssueDate.ToShortDateString();
            lbLicenseID.Text = internationalLicense.IssuedUsingLocalLicenseID.ToString();
            lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
            lbNationalID.Text = Person.NationalNo.ToString();
            pbPerson.ImageLocation = Person.ImagePath;
            lbInternationalID.Text = internationalLicense.InternationalLicenseID.ToString();
            lbApplicationID.Text = App.ApplicationID.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
