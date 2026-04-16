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
    public partial class ApplicationTypesForm : Form
    {
        public ApplicationTypesForm()
        {
            InitializeComponent();
        }

        private void ApplicationTypesForm_Load(object sender, EventArgs e)
        {
            RefreshList();
        }
        private void RefreshList()
        {
            dgvApplicationTypes.DataSource = clsApplicationType.GetAllApplicationTypes();
       
            lbRecordCount.Text = (dgvApplicationTypes.RowCount-1).ToString();

            dgvApplicationTypes.Dock = DockStyle.Fill;

            dgvApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplicationTypes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvApplicationTypes.BorderStyle = BorderStyle.None;
            dgvApplicationTypes.Margin = new Padding(0);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new UpdateApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshList();
        }
    }
}
