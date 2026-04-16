using DVLD.People;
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
using WindowsFormsApp3.Applications;
using WindowsFormsApp3.People;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp3.Applications
{
    public partial class ApplicationBasicInfo : UserControl
    {
        clsApplication App = new clsApplication();
        clsPeople Person = new clsPeople();
        public static int _ID = 0;
        

        public ApplicationBasicInfo()
        {
            if (_ID != 0)
            {
               
                App = clsApplication.FindApplication(_ID);
                Person = clsPeople.Find(App.ApplicantPersonID);
                InitializeComponent();
            }
        }
        public static void ID(int id = 0)
        {
            _ID = id;
        }

        private void ApplicationBasicInfo_Load(object sender, EventArgs e)
        {
            SetUC();
        }
        public void SetUC()
        {
            if (_ID != 0)
            {
                clsApplicationType AppType = clsApplicationType.Find(App.ApplicationTypeID);
                lbID.Text = clsApplication.GetApplicationID(_ID).ToString();
                lbFees.Text = "15";
                lbDate.Text = App.ApplicationDate.ToString();
                lbStatusDate.Text = App.LastStatusDate.ToString();
                lbCreatedBy.Text = App.CreatedByUserID.ToString();
                lbType.Text = AppType.ApplicationTypeTitle.ToString();
                lbFees.Text = AppType.ApplicationFees.ToString();
                lbApplicant.Text = Person.FirstName + " " + Person.SecondName + " " + Person.LastName;
                if (App.ApplicationStatus == 1)
                    lbStatus.Text = "New";
                else if (App.ApplicationStatus == 2)
                    lbStatus.Text = "Canceled";
                else
                    lbStatus.Text = "Completed";
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new PersonCardForm(App.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void gb_Enter(object sender, EventArgs e)
        {

        }
    }
}
