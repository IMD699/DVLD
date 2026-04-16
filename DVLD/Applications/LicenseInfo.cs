using DVLD.People;
using PeopleBusinessLayer;
using PeopleBusinessLayer.DetainedLicensesBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp3.Applications
{
    public partial class LicenseInfo : Form
    {
        clsPeople Person = new clsPeople();
        clsApplication App = new clsApplication();
        clsLicense License = new clsLicense();
        clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        clsDriver Driver = new clsDriver();
        
        public LicenseInfo(int ApplicationID )
        {
            App = clsApplication.FindApplication(ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            License = clsLicense.Find(clsApplication.GetApplicationID(ApplicationID));
            App0 = clsLocalDrivingLicenseApplication.Find(ApplicationID);
            Driver = clsDriver.Find(Person.PersonID);
        
            InitializeComponent();
        }

        public LicenseInfo(int LicenseID , bool Foor = false)
        {
            License = clsLicense.FindbyID(LicenseID);
            App = clsApplication.Find(License.ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            Driver = clsDriver.Find(Person.PersonID);

            InitializeComponent();
        }

        private void LicenseInfo_Load(object sender, EventArgs e)
        {
            lbClass.Text = clsLocalDrivingLicenseApplication.LicenseClassTitle(License.LicenseID);
            lbDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
            lbDriverID.Text = Driver.DriverID.ToString();
            lbExpritionDate.Text = License.ExpirationDate.ToShortDateString();
            if(Person.Gendor == 0)
            {
                lbGender.Text = "Male";
            }else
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
            if(License.IssueReason == 1)
            {
                lbIssueReson.Text = "First Time";
            }else if (License.IssueReason == 2)
            {
                lbIssueReson.Text = "Renew";
            }else if(License.IssueReason == 3)
            {
                lbIssueReson.Text = "Replacement for Damaged";
            }else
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
