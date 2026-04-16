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
    public partial class Tests : Form
    {
      int _TestNumber = 0;
      clsApplication App = new clsApplication();
      clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        int LicenseClassID = 0;
        public Tests(int TestNumber , int ApplicationID, int licenseClassID)
        {
            App = clsApplication.FindApplication(ApplicationID);
            App0 = clsLocalDrivingLicenseApplication.Find(ApplicationID);
            _TestNumber = TestNumber;
            DrivingLicenseApplicationInfo.ID(ApplicationID);
            ApplicationBasicInfo.ID(ApplicationID);
            InitializeComponent();
            LicenseClassID = licenseClassID;
        }

        private void Tests_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (_TestNumber == 1)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\view.png";
                lbTitle.Text = "Vision Test Appointment";
            }
            else if (_TestNumber == 2)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\test.png";
                lbTitle.Text = "Written Test Appointment";
            }
            else if (_TestNumber == 3)
            {
                pbTestPic.ImageLocation = @"C:\Users\DELL\source\repos\DVLD\Images\motorway.png";
                lbTitle.Text = "Street Test Appointment";
            }
            dataGridView1.DataSource = clsTestAppointment.GetTestAppointment(App0.LocalDrivingLicenseApplicationID, _TestNumber);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (clsTestAppointment.isTestAppointmentExist(App0.LocalDrivingLicenseApplicationID, _TestNumber , LicenseClassID) )
            {
                MessageBox.Show("Applicant has Already have an active Appointmane", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (clsApplication.GetPassedTests(App0.LocalDrivingLicenseApplicationID, LicenseClassID) == _TestNumber)
            {
                MessageBox.Show("Applicant has Already passed the test!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Form frm = new ScheduleTest(_TestNumber, App0.LocalDrivingLicenseApplicationID, false);
                frm.ShowDialog();
                dataGridView1.DataSource = clsTestAppointment.GetTestAppointment(App0.LocalDrivingLicenseApplicationID, _TestNumber);
             
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (((bool)dataGridView1.CurrentRow.Cells[3].Value))
            {
                editToolStripMenuItem.Enabled = false;
                takeTestToolStripMenuItem.Enabled = false;
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
                Form frm = new ScheduleTest(_TestNumber, App0.LocalDrivingLicenseApplicationID, true, ((int)dataGridView1.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
                dataGridView1.DataSource = clsTestAppointment.GetTestAppointment(App0.LocalDrivingLicenseApplicationID, _TestNumber);
      
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new TakeTest(_TestNumber, App0.LocalDrivingLicenseApplicationID, ((int)dataGridView1.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            dataGridView1.DataSource = clsTestAppointment.GetTestAppointment(App0.LocalDrivingLicenseApplicationID, _TestNumber);
        }
    }
}
