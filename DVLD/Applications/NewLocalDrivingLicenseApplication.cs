using DVLD;
using DVLD.People;
using PeopleBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class NewLocalDrivingLicenseApplication : Form
    {
        clsApplication App = new clsApplication();
        public NewLocalDrivingLicenseApplication()
        {
            PersonCard.ID(0);
            InitializeComponent();
        }
        private int _PersonID = 0;

        private void NewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            SetForm();
        }

        void SetForm()
        {

            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            DataTable dtLicenseClasses = clsApplication.GetAllLicenseClasses();
            foreach (DataRow row in dtLicenseClasses.Rows)
            {

                cbLicenseClass.Items.Add(row["ClassName"]);

            }
            cbLicenseClass.SelectedIndex = 2;
            lbApplicationFees.Text = "15";
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabControl1_Selecting_1(object sender, TabControlCancelEventArgs e)
        {
            if (_PersonID == 0)
            {
                if (e.TabPage == ApplicationInfo)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _PersonID = PersonCard._ID;
            btnSave.Enabled = true;
            tabControl1.SelectedIndex = 1;
        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int Index = (cbLicenseClass.SelectedIndex + 1);
            if (clsApplication.isApplicationExist(_PersonID , Index))
            {
                MessageBox.Show("You have an Active Application for the same Class", "Error" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                App.ApplicantPersonID = _PersonID;
                App.ApplicationDate = DateTime.Now;
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                App.ApplicationTypeID = 1;
                App.ApplicationStatus = 1;
                App.LastStatusDate = DateTime.Now;
                App.PaidFees = 15;
                if (App.Save(Index))
                {
                    MessageBox.Show("Application Added!", "Done", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("There was an Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
