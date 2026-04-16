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
    public partial class DrivingLicenseApplicationInfo : UserControl
    {
        clsApplication App = new clsApplication();
        clsLocalDrivingLicenseApplication App0 = new clsLocalDrivingLicenseApplication();
        static int _ID = 0;
        public DrivingLicenseApplicationInfo(int iD)
        {
            

            InitializeComponent();
        }
        public static void ID(int id = 0)
        {
            _ID = id;
        }
        public DrivingLicenseApplicationInfo()
        {
            if (_ID != 0)
            {
                App = clsApplication.FindApplication(_ID);
                App0 = clsLocalDrivingLicenseApplication.Find(_ID);
                InitializeComponent();
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void DrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            if (_ID != 0)
            {
                lbID.Text = _ID.ToString();
                lbLicenseName.Text = clsLocalDrivingLicenseApplication.LicenseClassTitle(App0.LicenseClassID);
                lbPassedTests.Text = clsApplication.GetPassedTests(_ID).ToString() + "/3";
            }
        }
    }
}
