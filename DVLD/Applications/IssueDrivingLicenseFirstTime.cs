using DVLD;
using DVLD.People;
using PeopleBusinessLayer;
using PeopleBusinessLayer.ApplicationTypesBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class IssueDrivingLicenseFirstTime : Form
    {
        int _TestNumber = 0;
        clsApplication App = new clsApplication();
        clsPeople Person = new clsPeople();
        clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        int licenseClassID = 0;
        clsLicense License = new clsLicense();
        public IssueDrivingLicenseFirstTime(int ApplicationID, int licenseClassID)
        {
            App = clsApplication.FindApplication(ApplicationID);
            App0 = clsLocalDrivingLicenseApplication.Find(ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            ApplicationBasicInfo.ID(ApplicationID);
            DrivingLicenseApplicationInfo.ID(ApplicationID);
            this.licenseClassID = licenseClassID;
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool isfound = clsDriver.isDriverExist(Person.PersonID);
            clsDriver Driver = new clsDriver();
            if (!isfound)
            {

                Driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                Driver.CreatedDate = DateTime.Now;
                Driver.PersonID = Person.PersonID;
                if (Driver.Save())
                {
                    License.LicenseClass = this.licenseClassID;
                    License.ApplicationID = App0.ApplicationID;
                    License.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    License.IsActive = true;
                    License.IssueDate = DateTime.Now;
                    License.IssueReason = 1;
                    License.DriverID = Driver.DriverID;
                    License.ExpirationDate = DateTime.Now.AddYears(clsApplication.GetLicenseLength(licenseClassID));
                    License.PaidFees = clsApplication.GetLicenseFees(licenseClassID);
                    if (!string.IsNullOrEmpty(tbNotes.Text))
                    {
                        License.Notes = tbNotes.Text;
                    }
                    else
                    {
                        License.Notes = null;
                    }
                    if (License.Save())
                    {
                        MessageBox.Show($@"License has been Added With ID = {License.LicenseID} ", "Complete", MessageBoxButtons.OK);
                        App.ApplicationStatus = 3;
                        App.LastStatusDate = DateTime.Now;
                        App.Save();
                        this.Close();
                    }
                }
            }
            else if (isfound)
            {
                Driver = clsDriver.Find(Person.PersonID);
                License.LicenseClass = this.licenseClassID;
                License.ApplicationID = App0.ApplicationID;
                License.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                License.IsActive = true;
                License.IssueDate = DateTime.Now;
                License.IssueReason = 1;
                License.DriverID = Driver.DriverID;
                License.ExpirationDate = DateTime.Now.AddYears(clsApplication.GetLicenseLength(licenseClassID));
                License.PaidFees = clsApplication.GetLicenseFees(licenseClassID);

                if (!string.IsNullOrEmpty(tbNotes.Text))
                {
                    License.Notes = tbNotes.Text;
                }
                if (License.Save())
                {
                    MessageBox.Show($@"License has been Added With ID = {License.LicenseID} ", "Complete", MessageBoxButtons.OK);
                    App.ApplicationStatus = 3;
                    App.Save();
                    this.Close();
                }
            }






        }
    }
}
