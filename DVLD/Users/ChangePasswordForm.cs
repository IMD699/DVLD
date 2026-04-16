using PeopleBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Users
{
    public partial class ChangePasswordForm : Form
    {
        clsUser User = new clsUser();
        public ChangePasswordForm(clsUser user)
        {
            User = user;
            UserInfo.ID(User.UserID);
            InitializeComponent();
          
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
            
        }

        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            if (tbCurrentPassword.Text != User.Password)
            {
                errorProvider1.SetError(tbCurrentPassword, "Password is not the same");

            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void tbConfirmPassword_MouseLeave(object sender, EventArgs e)
        {
            if (tbConfirmPassword.Text != tbNewPassword.Text)
            {
                errorProvider1.SetError(tbConfirmPassword, "Password is not the same");

            }
            else
            {
                errorProvider1.Clear();
            }
        }
        bool CheckValue()
        {
            if (!string.IsNullOrEmpty(tbCurrentPassword.Text) && !string.IsNullOrEmpty(tbConfirmPassword.Text) && !string.IsNullOrEmpty(tbNewPassword.Text))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (CheckValue())
            {
                if ((tbCurrentPassword.Text == User.Password) && (tbNewPassword.Text == tbConfirmPassword.Text))
                {
                    User = new clsUser(User.UserID, User.PersonID, User.UserName, tbNewPassword.Text, User.IsActive);
                    if (User.Save())
                    {
                        MessageBox.Show("Password Changed Succusfully", "Done");
                    }
                    else
                    {
                        MessageBox.Show("Error changing Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    
                }
                else
                {
                    MessageBox.Show("Password are not the same", "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill all the blanks", "Error" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
