using DVLD;
using PeopleBusinessLayer;
using PeopleBusinessLayer.ApplicationTypesBusinessLayer;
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
    public partial class NewInternationalDrivingLicense : Form
    {
        clsLicense License = clsLicense.FindbyID(DrivingLicenseInfo.ID);
        public NewInternationalDrivingLicense()
        {
            InitializeComponent();
        }

        private void NewInternationalDrivingLicense_Load(object sender, EventArgs e)
        {
            clsApplicationType AppType = clsApplicationType.Find(6);
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbExpirationDate.Text = DateTime.Now.AddYears(10).ToShortDateString();
            lbIssueDate.Text = DateTime.Now.ToShortDateString();
            lbUserID.Text = clsGlobal.CurrentUser.UserName;
            lbFees.Text = AppType.ApplicationFees.ToString();
            

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DrivingLicenseInfo.iD(0);
            this.Close();
        }

        private void drivingLicenseInfo1_Click(object sender, EventArgs e)
        {

        }

        private void lbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (clsLicense.isLicenseExist(DrivingLicenseInfo.ID))
            {
                clsLicense l = clsLicense.FindbyID(DrivingLicenseInfo.ID);
                Form frm = new LicenseHistory(l.ApplicationID);
                frm.ShowDialog();
            }
        }

        private void drivingLicenseInfo1_MouseClick(object sender, MouseEventArgs e)
        {
            if (License != null)
            {
                lbLocalLicenseID.Text = License.LicenseID.ToString();
                lbShowLicenseHistory.Enabled = true;
            }
            else
            {
                lbShowLicenseHistory.Enabled = true;
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID(DrivingLicenseInfo.ID);
            if(License != null && License.IsActive && License.ExpirationDate > DateTime.Now && !clsInternationalLicense.isInternationalLicenseExist(License.DriverID) && License.LicenseClass == 3)
            {
                clsApplication App = new clsApplication();
                App.ApplicationDate = DateTime.Now;
                App.ApplicationStatus = 3;
                App.ApplicationTypeID = 6;
                App.PaidFees = clsApplicationType.GetLicenseFees(6);
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                App.LastStatusDate = DateTime.Now;
                App.ApplicantPersonID = clsApplication.GetPersonID(License.LicenseID);
                if(App.Save())
                {
                    clsInternationalLicense NewLicense = new clsInternationalLicense();
                    NewLicense.ApplicationID = App.ApplicationID;
                    NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    NewLicense.IssuedUsingLocalLicenseID = License.LicenseID;
                    NewLicense.IssueDate = License.IssueDate;
                    NewLicense.ExpirationDate = License.ExpirationDate;
                    NewLicense.IsActive = true;
                    NewLicense.DriverID = License.DriverID;
                    if (NewLicense.Save())
                    {
                        MessageBox.Show($@"License has been Added with ID = {NewLicense.InternationalLicenseID} ", "Done", MessageBoxButtons.OK);
                        lbILApplicationID.Text = NewLicense.ApplicationID.ToString();
                        lbLocalLicenseID.Text = NewLicense.IssuedUsingLocalLicenseID.ToString();
                        lbILiccenseID.Text = NewLicense.InternationalLicenseID.ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("You cant Add an international license to this Driver", "Error", MessageBoxButtons.OK , MessageBoxIcon.Error);
            }
        }
    }
}
