using DVLD;
using PeopleBusinessLayer;
using PeopleBusinessLayer.ApplicationTypesBusinessLayer;
using PeopleBusinessLayer.DetainedLicensesBusinessLayer;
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
    public partial class ReleaseDetainedLicense : Form
    {
        int _ID = 0;
        clsDetainedLicense DetainedLicense = new clsDetainedLicense();
        public ReleaseDetainedLicense(int id)
        {
            _ID = id;
            DrivingLicenseInfo.iD(id);
            InitializeComponent();
        }
        private void ReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            DetainedLicense = clsDetainedLicense.FindByLicenseID(_ID);
            if (_ID != 0)
            {
                
                lbApplicationFees.Text = clsApplicationType.GetLicenseFees(5).ToString();
                lbDetainDate.Text = DetainedLicense.DetainDate.ToShortDateString();
                lbDetainID.Text = DetainedLicense.DetainID.ToString();
                lbFineFees.Text = DetainedLicense.FineFees.ToString();
                int totalfees = DetainedLicense.FineFees + clsApplicationType.GetLicenseFees(5);
                lbTotalFees.Text = totalfees.ToString();
                lbUserID.Text = DetainedLicense.CreatedByUserID.ToString();
                lbLicenseID.Text = DetainedLicense.LicenseID.ToString();
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID(_ID);
            if (License != null && License.ExpirationDate > DateTime.Now && clsDetainedLicense.isDetainedLicenseExist(_ID))
            {
                clsDriver Driver = clsDriver.FindByDriverID(License.DriverID);
                clsApplication App = new clsApplication();
                App.ApplicationStatus = 3;
                App.ApplicationDate = DateTime.Now;
                App.ApplicantPersonID = Driver.PersonID;
                App.ApplicationTypeID = 5;
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                App.PaidFees = clsApplicationType.GetLicenseFees(App.ApplicationTypeID);
                if (App.Save())
                {
                    DetainedLicense.IsReleased = true;
                    DetainedLicense.ReleaseApplicationID = App.ApplicationID;
                    DetainedLicense.ReleasedByUserID = clsGlobal.CurrentUser.UserID;
                    DetainedLicense.ReleaseDate = DateTime.Now;
                    
                    License.IsActive = true;
                    if(License.Save() && DetainedLicense.Save())
                    {
                        MessageBox.Show("License has been Released!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lbApplicationID.Text = DetainedLicense.ReleaseApplicationID.ToString();
                    }
                }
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
            DrivingLicenseInfo.iD(0);
            this.Close();
        }
    }
}