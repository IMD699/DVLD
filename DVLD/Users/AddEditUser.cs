using PeopleBusinessLayer;
using System;
using System.Windows.Forms;
using DVLD.People;

namespace DVLD.Users
{
    public partial class AddEditUser : Form
    {
        private int _PersonID = 0;
        private int _UserID = 0;
        clsUser User = new clsUser();
        public AddEditUser()
        {
            InitializeComponent();
            PersonCard.ID(0);
        }

        public AddEditUser(int PersonID  , int UserID )
        {
            InitializeComponent();
            lbAddUpdateUser.Text = "Update User";
            _PersonID = PersonID;
            _UserID = UserID;
            PersonCard.ID(PersonID);
            User = clsUser.Find(_UserID);
            lbUserID.Text = User.UserID.ToString();
            tbUserName.Text = User.UserName.ToString();
            tbPassword.Text = User.Password.ToString();
        }
     

  
        
        private void tbConfirmPassword_MouseLeave(object sender, EventArgs e)
        {
            if (tbConfirmPassword.Text != tbPassword.Text)
            {
                errorProvider1.SetError(tbConfirmPassword, "Password is not the same");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void AddNewUser_Load(object sender, EventArgs e)
        {
        }
        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _PersonID = PersonCard._ID;
            btnSave.Enabled = true;
            tabControl1.SelectedIndex = 1;
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (_PersonID == 0)
            {
                if (e.TabPage == tpLoginInfo)
                {
                    e.Cancel = true;
                }
            }
        }
        private bool CheckValues()
        {
            if (!string.IsNullOrEmpty(tbPassword.Text) && !string.IsNullOrEmpty(tbUserName.Text) &&
                !string.IsNullOrEmpty(tbConfirmPassword.Text) && tbPassword.Text == tbConfirmPassword.Text)
                return true;
            else
                return false;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (CheckValues())
            {
                bool IsActive = false;
                if (cbIsActive.Checked)
                    IsActive = true;
                else IsActive = false;
                if (_UserID == 0)
                {
                    if (!clsUser.isUserExist(_PersonID))
                    {


                        
                        User.IsActive = IsActive;
                        User.UserName = tbUserName.Text;
                        User.Password = tbPassword.Text;
                        User.PersonID = _PersonID;
                        if (User.Save())
                        {
                            MessageBox.Show("User Added!", "Message", MessageBoxButtons.OK);
                            lbUserID.Text = User.UserID.ToString();
                        }
                        else
                            MessageBox.Show("Error Adding User", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("User Already there!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (_UserID != 0)
                {
                   
                    User = new clsUser(_UserID, _PersonID, tbUserName.Text, tbPassword.Text, IsActive);
                    if (User.Save())
                    {
                        MessageBox.Show("User Edited!", "Message", MessageBoxButtons.OK);
                        lbUserID.Text = User.UserID.ToString();
                    }
                    else
                        MessageBox.Show("Error Editing User", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                MessageBox.Show("Please fill all the informations", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
