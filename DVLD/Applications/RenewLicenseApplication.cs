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
  
    public partial class RenewLicenseApplication : Form
    {
        
        public RenewLicenseApplication()
        {
            InitializeComponent();
        }

        private void RenewLicenseApplication_Load(object sender, EventArgs e)
        {
            clsApplicationType AppType = clsApplicationType.Find(6);
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbExpirationDate.Text = DateTime.Now.AddYears(10).ToShortDateString();
            lbIssueDate.Text = DateTime.Now.ToShortDateString();
            lbUserID.Text = clsGlobal.CurrentUser.UserName;
           
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID(DrivingLicenseInfo.ID);
            if(License != null && License.ExpirationDate<DateTime.Now && License.IsActive)
            {
                clsDriver Driver = clsDriver.FindByDriverID(License.DriverID);
                clsApplication App = new clsApplication();
                App.ApplicationStatus = 3;
                App.ApplicationDate = DateTime.Now;
                App.ApplicantPersonID = Driver.PersonID;
                App.ApplicationTypeID = 2;
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                App.PaidFees = clsApplicationType.GetLicenseFees(App.ApplicationTypeID);
                if (App.Save())
                {
                    clsLicense NewLicense = new clsLicense();
                    NewLicense.LicenseClass = License.LicenseClass;
                    NewLicense.ApplicationID = App.ApplicationID;
                    NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    NewLicense.IsActive = true;
                    NewLicense.IssueDate = DateTime.Now;
                    NewLicense.IssueReason = 2;
                    NewLicense.DriverID = Driver.DriverID;
                    NewLicense.ExpirationDate = DateTime.Now.AddYears(clsApplication.GetLicenseLength(License.LicenseClass));
                    NewLicense.PaidFees = License.PaidFees;
                    if (!string.IsNullOrEmpty(tbNotes.Text))
                    {
                        NewLicense.Notes = tbNotes.Text;
                    }
                    else
                    {
                        NewLicense.Notes = null;
                    }
                    License.IsActive = false;
                    if (License.Save() && NewLicense.Save())
                    {
                        MessageBox.Show($@"License has been Renewed With ID = {NewLicense.LicenseID} ", "Complete", MessageBoxButtons.OK);
                        lbApplicationID.Text = App.ApplicationID.ToString();
                        lbOldLicenseID.Text = License.LicenseID.ToString();
                        lbRenewdLiccenseID.Text = NewLicense.LicenseID.ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("You cant Renew this License", "Error", MessageBoxButtons.OK , MessageBoxIcon.Error);
            }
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

        private void btnClose_Click(object sender, EventArgs e)
        {DrivingLicenseInfo.iD(0);
            this.Close();
        }
    }
}
