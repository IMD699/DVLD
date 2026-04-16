using DVLD;
using DVLD.People;
using PeopleBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class TakeTest : Form
    {
        int _TestNumber = 0;
        clsApplication App = new clsApplication();
        clsPeople Person = new clsPeople();
        clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        clsTestType TestType = new clsTestType();
        clsTestAppointment testAppointment = new clsTestAppointment();
        public TakeTest(int TestNumber, int ApplicationID, int TetsAppointmentID)
        {
            App = clsApplication.FindApplication(ApplicationID);
            App0 = clsLocalDrivingLicenseApplication.Find(ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            TestType = clsTestType.Find(TestNumber);
            _TestNumber = TestNumber;
            testAppointment = clsTestAppointment.Find(TetsAppointmentID);

            InitializeComponent();
        }

        private void TakeTest_Load(object sender, EventArgs e)
        {
            if (_TestNumber == 1)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\view.png";

            }
            else if (_TestNumber == 2)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\test.png";

            }
            else if (_TestNumber == 3)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\motorway.png";

            }
            lbID.Text = App0.LocalDrivingLicenseApplicationID.ToString();
            lbClass.Text = clsLocalDrivingLicenseApplication.LicenseClassTitle(App0.LicenseClassID);
            lbName.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
            lbFees.Text = TestType.TestTypeFees.ToString();
            lbDate.Text = testAppointment.AppointmentDate.ToString();
            lbTrial.Text = clsTest.TestsTrials(App0.LocalDrivingLicenseApplicationID , _TestNumber).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("are you sure you want to perform Test?" , "confirm" , MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                clsTest Test = new clsTest();
                Test.TestAppointmentID = testAppointment.TestAppointmentID;
                if (rbFail.Checked)
                {
                    Test.TestResult = false;
                }
                else if (rbPass.Checked)
                {
                    Test.TestResult = true;
                }

                if (tbNotes.Text != null)
                {
                    Test.Notes = tbNotes.Text;
                }
                Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if (Test.Save())
                {
                    testAppointment.IsLocked = true;
                    testAppointment.Save();
                    MessageBox.Show("Test has been taken!", "Done", MessageBoxButtons.OK);
                    /* if (rbPass.Checked && _TestNumber == 3)
                     {
                         clsDriver Driver = new clsDriver();
                         Driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                         Driver.CreatedDate = DateTime.Now;
                         Driver.PersonID = Person.PersonID;
                         if (Driver.Save())
                         {
                             MessageBox.Show("New Driver has been Added", "Done", MessageBoxButtons.OK);
                         }

                     }
                    */

                    this.Close();
                }
            }
        }
    }
}
