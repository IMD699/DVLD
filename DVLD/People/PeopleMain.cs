using System;
using System.Data;
using System.Windows.Forms;
using WindowsFormsApp3.People;

namespace DVLD.People
{
    public partial class PeopleMain : Form
    {
        public PeopleMain()
        {
            InitializeComponent();
        }

        private void _RefreshList()
        {
            dgvPeople.DataSource = clsPeople.GetAllPeoples();
            int Records = dgvPeople.RowCount;
            lbRecords.Text = Records.ToString();
            cbFilters.SelectedIndex = 0;
        }
        private void FiltersSet()
        {
            cbFilters.Items.Add("Null");
            cbFilters.Items.Add("PersonID");
            cbFilters.Items.Add("NationalNo");
            cbFilters.Items.Add("FirstName");
            cbFilters.Items.Add("SecondName");
            cbFilters.Items.Add("ThirdName");
            cbFilters.Items.Add("LastName");
            cbFilters.Items.Add("Gendor");
            cbFilters.Items.Add("Phone");
            cbFilters.Items.Add("Email");
            cbFilters.Items.Add("Nationality");
        }
        private void PeopleMain_Load(object sender, EventArgs e)
        {
            FiltersSet();
            _RefreshList();
           
        }
        private bool DeletePerson()
        {
            return clsPeople.DeletePeople((int)dgvPeople.CurrentRow.Cells[0].Value);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pbAddPeople_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditersonForm();
            frm.ShowDialog();
            _RefreshList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to delete Person [" + dgvPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete",
                MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (DeletePerson())
                {
                    MessageBox.Show("Person Deleted Successfully.");
                    _RefreshList();
                }

                else
                    MessageBox.Show("Person is not deleted.");

            }




        }
        private void _EditPerson()
        {
            Form frmEdit = new AddEditersonForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frmEdit.ShowDialog();

        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _EditPerson();
            _RefreshList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            {
                tbFilter.Visible = false;
                _RefreshList();
            }
            else tbFilter.Visible = true;
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {

            Filter(tbFilter.Text.ToString());
        }

        private void Filter(string Value)
        {
            DataView peopledv = clsPeople.GetAllPeoples().DefaultView;
          
            string column = cbFilters.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(tbFilter.Text) && column != "PersonID")
            {

                peopledv.RowFilter = column + " LIKE '%" + Value + "%'";
            }
            else if (!string.IsNullOrEmpty(tbFilter.Text) && column == "PersonID")
            {
                peopledv.RowFilter = column + "='" + Value + "'";
            }
            else if(cbFilters.SelectedIndex == 0 || string.IsNullOrEmpty(tbFilter.Text))
            {
                peopledv = clsPeople.GetAllPeoples().DefaultView;
            }
            dgvPeople.DataSource = peopledv;
        }

        private void tbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            string filter = cbFilters.SelectedItem?.ToString();

            if (filter == "PersonID" || filter == "UserID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void cmsAddAndDelete_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void showPersonCardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new PersonCardForm((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
