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
    public partial class InternationalLicenses : frmParent
    {
        public InternationalLicenses() : base(clsApplication.GetAllInternationalApplications(),
            @"C:\Users\DELL\source\repos\DVLD\Images\application.png", "International Driveing License Applications")
        {
            InitializeComponent();
        }

        private void InternationalLicenses_Load(object sender, EventArgs e)
        {
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new People.PersonCardForm(clsApplication.GetPersonID((int)dataGridView1.CurrentRow.Cells[3].Value));
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            Form frm = new LicenseHistory((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new InternationalLicenseInfo((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }
    }
}
