using DVLD;
using PeopleBusinessLayer;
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
    public partial class DetainLicense : Form
    {
        public DetainLicense()
        {
            InitializeComponent();
        }

        private void DetainLicense_Load(object sender, EventArgs e)
        {
            lbUserID.Text = clsGlobal.CurrentUser.UserName;
            lbDetainDate.Text = DateTime.Now.ToShortDateString();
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

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID(DrivingLicenseInfo.ID);
            if (License != null && License.ExpirationDate > DateTime.Now && License.IsActive && 
                !clsDetainedLicense.isDetainedLicenseExist(License.LicenseID) && !string.IsNullOrEmpty(tbFees.Text))
            {
                clsDetainedLicense detainedLicense = new clsDetainedLicense();
                detainedLicense.LicenseID = License.LicenseID;
                detainedLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                detainedLicense.FineFees = Convert.ToInt32(tbFees.Text);
                detainedLicense.IsReleased = false;
                detainedLicense.DetainDate = DateTime.Now;
                detainedLicense.ReleaseDate = null;
                detainedLicense.ReleaseApplicationID = null;
                detainedLicense.ReleasedByUserID = null;
                License.IsActive = false;
                if (detainedLicense.Save() && License.Save())
                {
                    MessageBox.Show($@"License has been Detained with ID = {detainedLicense.DetainID}", "Done", MessageBoxButtons.OK);
                    lbDetainID.Text = detainedLicense.DetainID.ToString();
                    lbLicenseID.Text = License.LicenseID.ToString();
                }
                else
                {
                    MessageBox.Show("Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DrivingLicenseInfo.iD(0);
            this.Close();
        }
    }
}
