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
    public partial class DriversList : frmParent
    {
        public DriversList() : base(clsApplication.GetAllDrivers(),
            @"C:\Users\DELL\source\repos\DVLD\Images\driver.png", "Drivers List")
        {
            InitializeComponent();
        }

        private void DriversList_Load(object sender, EventArgs e)
        {
            cbFilters.SelectedIndex = 0;
        }
        public void Filter(string Value)
        {
            DataView Usersdv = clsApplication.GetAllDrivers().DefaultView;

            string column = cbFilters.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "FullName" || column == "NationalNo"))
            {
                Usersdv.RowFilter = column + " LIKE '%" + Value + "%'";
            }
            else if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "DriverID" || column == "PersonID"))
            {
                Usersdv.RowFilter = column + "='" + Value + "'";
            }
            else if (cbFilters.SelectedIndex == 0 || string.IsNullOrEmpty(tbFilter.Text))
            {
                Usersdv = clsApplication.GetAllDrivers().DefaultView;
            }
            dataGridView1.DataSource = Usersdv;
        }
        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            Filter(tbFilter.Text);
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            {
                dataGridView1.DataSource = clsApplication.GetAllDrivers();
                tbFilter.Visible = false;
            }
            else
            {
                tbFilter.Visible = true;
            }
        }
    }
}
