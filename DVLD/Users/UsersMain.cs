using PeopleBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;
using DVLD.People;
using WindowsFormsApp3.Users;

namespace DVLD.Users
{
    public partial class UsersMain : Form
    {
        public UsersMain()
        {
            InitializeComponent();
        }

        private void UsersMain_Load(object sender, EventArgs e)
        {
            SetForm();
            RefreshList();

        }
        private void SetForm()
        {

            FiltersSet();

        }
        private void RefreshList()
        {
            dgvUsers.DataSource = clsUser.GetAllUsers();
            lbRecordsCount.Text = dgvUsers.RowCount.ToString();

            dgvUsers.Dock = DockStyle.Fill;

            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.Margin = new Padding(0);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbAddNewUser_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditUser();
            frm.ShowDialog();
            RefreshList();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditUser();
            frm.ShowDialog();
            RefreshList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditUser();
            RefreshList();
        }
        private void FiltersSet()
        {
            cbFilters.Items.Add("Null");
            cbFilters.Items.Add("UserID");
            cbFilters.Items.Add("UserName");
            cbFilters.Items.Add("PersonID");
            cbFilters.Items.Add("Name");
            cbFilters.Items.Add("IsActive");
            cbFilters.SelectedIndex = 0;
        }
        private void EditUser()
        {
            Form frmEdit = new AddEditUser((int)dgvUsers.CurrentRow.Cells[1].Value , (int)dgvUsers.CurrentRow.Cells[0].Value );
            frmEdit.ShowDialog();
        }
        private void Filter(string Value)
        {
            DataView Usersdv = clsUser.GetAllUsers().DefaultView;

            string column = cbFilters.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(tbFilter.Text) && column != "IsActive" && column != "PersonID" && column != "UserID")
            {

                Usersdv.RowFilter = column + " LIKE '%" + Value + "%'";
            }
            else if (column == "IsActive")
            {
                Usersdv.RowFilter = column + "=" + Value;
            }
            else if (!string.IsNullOrEmpty(tbFilter.Text) && (column == "PersonID" || column == "UserID"))
            {
                Usersdv.RowFilter = column + "='" + Value + "'";
            }
            else if (cbFilters.SelectedIndex == 0 || string.IsNullOrEmpty(tbFilter.Text))
            {
                Usersdv = clsUser.GetAllUsers().DefaultView;
            }
            dgvUsers.DataSource = Usersdv;
        }
        private bool DeleteUser()
        {
            return clsUser.DeleteUser((int)dgvUsers.CurrentRow.Cells[0].Value);
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to delete User [" + dgvUsers.CurrentRow.Cells[0].Value + "]", "Confirm Delete",
                MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (DeleteUser())
                {
                    MessageBox.Show("User Deleted Successfully.");
                    RefreshList();
                }

                else
                    MessageBox.Show("User is not deleted.");

            }
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            {
                tbFilter.Visible = false;
                RefreshList();
            }
            else if (cbFilters.SelectedIndex == 5)
            {
                tbFilter.Visible = false;
                cbActive.Visible = true;
            }
            else
            {
                tbFilter.Visible = true; cbActive.Visible = false;
            }
        }

        private void tbFilter_TextChanged_1(object sender, EventArgs e)
        {
            Filter(tbFilter.Text.ToString());
        }

        private void tbFilter_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            string filter = cbFilters.SelectedItem?.ToString();

            if (filter == "PersonID" || filter == "UserID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbActive.SelectedIndex == 0)
            {
                RefreshList();
            }
            else if (cbActive.SelectedIndex == 1)
            {
                Filter("1");
            }
            else if (cbActive.SelectedIndex == 2)
            {
                Filter("0");
            }
        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new UserInfoForm((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.Find((int)dgvUsers.CurrentRow.Cells[0].Value);
            Form frm = new ChangePasswordForm(User);
            frm.ShowDialog();
        }
    }
}
