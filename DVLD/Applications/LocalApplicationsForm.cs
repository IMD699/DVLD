using PeopleBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class LocalApplicationsForm : frmParent
    {
        public LocalApplicationsForm() : base(clsApplication.GetAllApplications(),
            @"C:\Users\DELL\source\repos\DVLD\Images\application.png", "Local Driveing License Applications")
        {
            InitializeComponent();
        }

        private void LocalApplicationsForm_Load(object sender, EventArgs e)
        {
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            cbFilters.SelectedIndex = 0;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form frm = new NewLocalDrivingLicenseApplication();
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            {
                tbFilter.Visible = false;
                cbStatus.Visible = false;
                dataGridView1.DataSource = clsApplication.GetAllApplications();
            }
            else if (cbFilters.SelectedIndex == 1 || cbFilters.SelectedIndex == 2 || cbFilters.SelectedIndex == 3)
            {
                cbStatus.Visible = false;
                tbFilter.Visible = true;
            }
            else if (cbFilters.SelectedIndex == 4)
            {
                tbFilter.Visible = false;
                cbStatus.Visible = true;
            }
        }
        public void Filter(string Value)
        {
            DataView Usersdv = clsApplication.GetAllApplications().DefaultView;

            string column = cbFilters.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "FullName" || column == "NationalNo"))
            {
                Usersdv.RowFilter = column + " LIKE '%" + Value + "%'";
            }
            else if (column == "Status")
            {
                Usersdv.RowFilter = column + "= '" + Value + "'";
            }
            else if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "LocalDrivingLicenseApplicationID"))
            {
                Usersdv.RowFilter = column + "='" + Value + "'";
            }
            else if (cbFilters.SelectedIndex == 0 || string.IsNullOrEmpty(tbFilter.Text))
            {
                Usersdv = clsApplication.GetAllApplications().DefaultView;
            }
            dataGridView1.DataSource = Usersdv;
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            Filter(tbFilter.Text);
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStatus.SelectedIndex == 0)
            {
                dataGridView1.DataSource = clsApplication.GetAllApplications();
            }
            else if (cbStatus.SelectedIndex == 1)
            {
                Filter("New");
            }
            else if (cbStatus.SelectedIndex == 2)
            {
                Filter("Canceled");
            }
            else if (cbStatus.SelectedIndex == 3)
            {
                Filter("Completed");
            }
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsApplication App = clsApplication.FindApplication((int)dataGridView1.CurrentRow.Cells[0].Value);
            if (App != null)
            {
                DialogResult result = MessageBox.Show("Are you sure You want To cancel this application?", "Confirm", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK)
                {
                    App.ApplicationStatus = 2;
                    App.LastStatusDate = DateTime.Now;
                    if (App.Save(0))
                    {
                        MessageBox.Show("Application has been Canceled", "Done", MessageBoxButtons.OK);
                        dataGridView1.DataSource = clsApplication.GetAllApplications();
                    }
                    else
                    {
                        MessageBox.Show("Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {

                }

            }
            else
            {
                MessageBox.Show("Error Canceling this application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ApplicationID = clsApplication.GetApplicationID(((int)dataGridView1.CurrentRow.Cells[0].Value));
            DialogResult result = MessageBox.Show("Are you sure You want To cancel this application?", "Confirm", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                if (clsApplication.DeleteApplication(ApplicationID))
                {
                    MessageBox.Show("Application has been Deleted", "Done", MessageBoxButtons.OK);
                    dataGridView1.DataSource = clsApplication.GetAllApplications();
                }
                else
                {
                    MessageBox.Show("Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }


        int GetClassIndex()
        {
            string className;
            className = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            if (className == "Class 1 - Small Motorcycle")
                return 1;
            else if (className == "Class 2 - Heavy Motorcycle License")
                return 2;
            else if (className == "Class 3 - Ordinary driving license")
                return 3;
            else if (className == "Class 4 - Commercial")
                return 4;
            else if (className == "Class 5 - Agricultural")
                return 5;
            else if (className == "Class 6 - Small and medium bus")
                return 6;
            else if (className == "Class 7 - Truck and heavy vehicle")
                return 7;
            else
                return -1;
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new Tests(1, ((int)dataGridView1.CurrentRow.Cells[0].Value) , GetClassIndex());
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void contextMenuStrip1_Opened(object sender, EventArgs e)
        {
            showLicenseToolStripMenuItem.Enabled = false;
            schduleTestToolStripMenuItem.Enabled = true;
            cancelToolStripMenuItem.Enabled = true;
            deleteToolStripMenuItem.Enabled = true;
            showDriverLicenseHistoryToolStripMenuItem.Enabled = false;
            if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "New")
            {
                int PassedTests = ((int)dataGridView1.CurrentRow.Cells[5].Value);
                if (PassedTests == 0)
                {
                    
                    scheduleVisionTestToolStripMenuItem.Enabled = true;
                    schduleWrittenTestToolStripMenuItem.Enabled = false;
                    schduleStreetTestToolStripMenuItem.Enabled = false;
                    issueLicenseToolStripMenuItem.Enabled = false;
                }
                else if (PassedTests == 1)
                {
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    schduleWrittenTestToolStripMenuItem.Enabled = true;
                    schduleStreetTestToolStripMenuItem.Enabled = false;
                    issueLicenseToolStripMenuItem.Enabled = false;
                }
                else if (PassedTests == 2)
                {
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    schduleWrittenTestToolStripMenuItem.Enabled = false;
                    schduleStreetTestToolStripMenuItem.Enabled = true;
                    issueLicenseToolStripMenuItem.Enabled = false;
                }
                else if (PassedTests == 3)
                {
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    schduleWrittenTestToolStripMenuItem.Enabled = false;
                    schduleStreetTestToolStripMenuItem.Enabled = false;
                    issueLicenseToolStripMenuItem.Enabled = true;
                }
            }
            else if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Completed")
            {
                schduleTestToolStripMenuItem.Enabled = false;
                issueLicenseToolStripMenuItem.Enabled = false;
                cancelToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                showLicenseToolStripMenuItem.Enabled = true;
                showDriverLicenseHistoryToolStripMenuItem.Enabled = true;

            } else if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Cancelled")
            {
                schduleTestToolStripMenuItem.Enabled = false;
                issueLicenseToolStripMenuItem.Enabled = false;
                cancelToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
            }

        }

        private void schduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new Tests(2, ((int)dataGridView1.CurrentRow.Cells[0].Value), GetClassIndex());
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void schduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new Tests(3, ((int)dataGridView1.CurrentRow.Cells[0].Value), GetClassIndex());
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void issueLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new IssueDrivingLicenseFirstTime((int)dataGridView1.CurrentRow.Cells[0].Value, GetClassIndex());
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void schduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new LicenseInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }

        private void showDriverLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new LicenseHistory((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            dataGridView1.DataSource = clsApplication.GetAllApplications();
        }
    }
}
