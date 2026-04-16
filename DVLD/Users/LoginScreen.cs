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
using DVLD.People;

namespace DVLD.Users
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser CurrentUser = clsUser.Find(tbUserName.Text.ToString() , tbPassword.Text.ToString());
            if(CurrentUser != null &&CurrentUser.IsActive == true)
            {
                clsGlobal.CurrentUser = CurrentUser;
                GetMainMenu();
            }
            else if (CurrentUser != null && CurrentUser.IsActive == false)
            {
                MessageBox.Show("User is not Active", "Error");
            }
            else
            {
                MessageBox.Show("User name or Password is nor correct", "Error");
            }
        }
        private void GetMainMenu()
        {
            Form frm = new MainMenu();
            frm.ShowDialog();
        }
    }
}
