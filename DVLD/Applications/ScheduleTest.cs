using DVLD;
using DVLD.People;
using PeopleBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class ScheduleTest : Form
    {
        int _TestNumber = 0;
        clsApplication App = new clsApplication();
        clsPeople Person = new clsPeople();
        clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        clsTestType TestType = new clsTestType();
        bool isUpdate = false;
        int TestAppointmentID = 0;
        public ScheduleTest(int TestNumber, int ApplicationID, bool isUpdate, int TetsAppointmentID = 0)
        {
            App = clsApplication.FindApplication(ApplicationID);
            App0 = clsLocalDrivingLicenseApplication.Find(ApplicationID);
            Person = clsPeople.Find(App.ApplicantPersonID);
            TestType = clsTestType.Find(TestNumber);
            _TestNumber = TestNumber;
            InitializeComponent();
            this.isUpdate = isUpdate;
            this.TestAppointmentID = TetsAppointmentID;
        }

        private void gbRetake_Enter(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ScheduleTest_Load(object sender, EventArgs e)
        {
            gbRetake.Enabled = false;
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
            dateTimePicker1.MinDate = DateTime.Now;
            if (clsTestAppointment.isTestAppointmentExist(App0.LocalDrivingLicenseApplicationID, _TestNumber, App0.LicenseClassID, true))
            {
                gbRetake.Enabled = true;
                int totalfees = (5 * clsTest.TestsTrials(App0.LocalDrivingLicenseApplicationID, _TestNumber)) + TestType.TestTypeFees;
                lbRetakeFees.Text = "5";
                lbTotalFees.Text = totalfees.ToString();
                lbRetakeID.Text = TestAppointmentID.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            clsTestAppointment testAppointment = new clsTestAppointment();
            if (!isUpdate)
            {


                testAppointment.PaidFees = TestType.TestTypeFees;
                testAppointment.LocalDrivingLicenseApplicationID = App0.LocalDrivingLicenseApplicationID;
                testAppointment.AppointmentDate = dateTimePicker1.Value;
                testAppointment.TestTypeID = TestType.TestTypeID;
                testAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                testAppointment.IsLocked = false;


            }
            else if (isUpdate)
            {
                testAppointment = clsTestAppointment.Find(TestAppointmentID);
                testAppointment.AppointmentDate = dateTimePicker1.Value;

            }
            if (gbRetake.Enabled)
            {
                clsApplication NewApp = new clsApplication();
                NewApp.ApplicantPersonID = Person.PersonID;
                NewApp.ApplicationDate = DateTime.Now;
                NewApp.ApplicationStatus = 1;
                NewApp.ApplicationTypeID = 7;
                NewApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if (NewApp.Save())
                {

                    clsTestAppointment OldAppointemnt = clsTestAppointment.Find(_TestNumber, App0.LocalDrivingLicenseApplicationID);
                    testAppointment.RetakeTestApplicationID = OldAppointemnt.TestAppointmentID;
                }

            }
            if (testAppointment.Save())
            {
                MessageBox.Show("Appointment has been Made", "Done", MessageBoxButtons.OK);
                this.Close();
            }
        }
    }
}
