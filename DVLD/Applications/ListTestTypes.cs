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
    public partial class ListTestTypes : Form
    {
        public ListTestTypes()
        {
            InitializeComponent();
        }

        private void ListTestTypes_Load(object sender, EventArgs e)
        {
            RefreshList();
        }
        private void RefreshList()
        {
            dgvTestTypes.DataSource = clsTestType.GetAllTestTypes();

            dgvTestTypes.Text = (dgvTestTypes.RowCount - 1).ToString();

            dgvTestTypes.Dock = DockStyle.Fill;

            dgvTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTestTypes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvTestTypes.BorderStyle = BorderStyle.None;
            dgvTestTypes.Margin = new Padding(0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void editToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form form = new EditTestTypes((int)dgvTestTypes.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshList();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
