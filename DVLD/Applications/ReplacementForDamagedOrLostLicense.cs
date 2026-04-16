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
    public partial class ReplacementForDamagedOrLostLicense : Form
    {
        public ReplacementForDamagedOrLostLicense()
        {
            InitializeComponent();
        }

        private void ReplacementForDamagedOrLostLicense_Load(object sender, EventArgs e)
        {
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbApplicationFees.Text = "5";
            lbUserID.Text = clsGlobal.CurrentUser.UserName;

        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamagedLicense.Checked)
            {
                lbApplicationFees.Text = "5";
            }
            else
            {
                lbApplicationFees.Text = "10";
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID(DrivingLicenseInfo.ID);
            if (License != null && License.ExpirationDate > DateTime.Now && License.IsActive)
            {
                clsDriver Driver = clsDriver.FindByDriverID(License.DriverID);
                clsApplication App = new clsApplication();
                App.ApplicationStatus = 3;
                App.ApplicationDate = DateTime.Now;
                App.ApplicantPersonID = Driver.PersonID;
                if (rbDamagedLicense.Checked)
                {
                    App.ApplicationTypeID = 4;
                }else if (rbLostLicense.Checked)
                {
                    App.ApplicationTypeID = 3;
                }
                App.PaidFees = clsApplicationType.GetLicenseFees(App.ApplicationTypeID);
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if (App.Save())
                {
                    clsLicense NewLicense = new clsLicense();
                    NewLicense.LicenseClass = License.LicenseClass;
                    NewLicense.ApplicationID = App.ApplicationID;
                    NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    NewLicense.IsActive = true;
                    NewLicense.IssueDate = DateTime.Now;
                    if (rbDamagedLicense.Checked)
                    {
                        NewLicense.IssueReason = 3;
                    }
                    else if (rbLostLicense.Checked)
                    {
                        NewLicense.IssueReason = 4;
                    }
                    NewLicense.DriverID = License.DriverID;
                    NewLicense.ExpirationDate = License.ExpirationDate;
                    NewLicense.PaidFees = License.PaidFees;
                    NewLicense.Notes = License.Notes;
                    License.IsActive = false;
                    if (License.Save() && NewLicense.Save())
                    {
                        MessageBox.Show($@"License has been Replaced With ID = {NewLicense.LicenseID} ", "Complete", MessageBoxButtons.OK);
                        lbApplicationID.Text = App.ApplicationID.ToString();
                        lbOldLicenseID.Text = License.LicenseID.ToString();
                        lbReplacedLiccenseID.Text = NewLicense.LicenseID.ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("You cant Replace this License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        {
            this.Close();
        }
    }
}
