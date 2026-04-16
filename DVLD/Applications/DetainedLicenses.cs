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
    public partial class DetainedLicenses : frmParent
    {
        public DetainedLicenses() : base(clsDetainedLicense.GetAllDetainedLicenses(),
            @"C:\Users\DELL\source\repos\DVLD\Images\delete (1).png", "List Detained Licenses")
        {
            InitializeComponent();
        }
        private void DetainedLicenses_Load(object sender, EventArgs e)
        {
            cbFilters.SelectedIndex = 0;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {

        }
        public void Filter(string Value)
        {
            DataView Usersdv = clsDetainedLicense.GetAllDetainedLicenses().DefaultView;

            string column = cbFilters.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "FullName" || column == "NationalNo"))
            {
                Usersdv.RowFilter = column + " LIKE '%" + Value + "%'";
            }
            else if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "DetainID" || column == "ReleaseApplicationID"))
            {
                Usersdv.RowFilter = column + "='" + Value + "'";
            }
            else if (cbFilters.SelectedIndex == 0 || string.IsNullOrEmpty(tbFilter.Text))
            {
                Usersdv = clsDetainedLicense.GetAllDetainedLicenses().DefaultView;
            }
            dataGridView1.DataSource = Usersdv;
        }
        private void tbFilter_TextChanged_1(object sender, EventArgs e)
        {
            Filter(tbFilter.Text);
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            {
                dataGridView1.DataSource = clsDetainedLicense.GetAllDetainedLicenses();
                tbFilter.Visible = false;
            }
            else
            {
                tbFilter.Visible = true;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form frm = new DetainLicense();
            frm.ShowDialog();
            dataGridView1.DataSource = clsDetainedLicense.GetAllDetainedLicenses();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new People.PersonCardForm(clsApplication.GetPersonID((int)dataGridView1.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new LicenseInfo((int)dataGridView1.CurrentRow.Cells[1].Value , false);
            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLicense License = clsLicense.FindbyID((int)dataGridView1.CurrentRow.Cells[1].Value);
            Form frm = new LicenseHistory(License.ApplicationID);
            frm.ShowDialog();
        }

        private void releaseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ReleaseDetainedLicense((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            dataGridView1.DataSource = clsDetainedLicense.GetAllDetainedLicenses();
        }

        private void contextMenuStrip1_Opened(object sender, EventArgs e)
        {
            if (clsDetainedLicense.isDetainedLicenseExist((int)dataGridView1.CurrentRow.Cells[1].Value))
            {
                releaseLicenseToolStripMenuItem.Enabled = true;
            }
            else
            {
                releaseLicenseToolStripMenuItem.Enabled = false;
            }
        }
    }
}
