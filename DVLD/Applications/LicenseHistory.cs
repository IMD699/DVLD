using DVLD.People;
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
    public partial class LicenseHistory : Form
    {
        clsDriver Driver = new clsDriver();
        public LicenseHistory(int ApplicationID)
        {
            clsApplication App = new clsApplication();
            App = clsApplication.FindApplication(ApplicationID);
            if (App == null){
                App = clsApplication.Find(ApplicationID);
            }
            Driver = clsDriver.Find(App.ApplicantPersonID);
            PersonCard.ID(App.ApplicantPersonID);
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LicenseHistory_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = clsLicense.GetAllLocalLicenses(Driver.DriverID);
            dataGridView2.DataSource = clsLicense.GetAllInternationalLicenses(Driver.DriverID);
        }

        private void licenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex == 0)
            {
                Form frm = new LicenseInfo((int)dataGridView1.CurrentRow.Cells[0].Value , false);
                frm.ShowDialog();
            }else if (tabControl1.SelectedIndex == 1)
            {
                Form frm = new InternationalLicenseInfo((int)dataGridView2.CurrentRow.Cells[1].Value);
                frm.ShowDialog();
            }
        }
    }
}
