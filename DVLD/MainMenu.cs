using System;
using System.Drawing;
using System.Windows.Forms;
using DVLD.People;
using System.IO;
using WindowsFormsApp3.Users;
using WindowsFormsApp3.Applications;
namespace DVLD
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new Size(1200, 450);
            SetMenuStrip();
        }
        private void SetMenuStrip()
        {
        
            menuStrip1.Height = 90;
            menuStrip1.ImageScalingSize = new Size(64, 64); // كبير للقائمة الرئيسية
            menuStrip1.GripStyle = ToolStripGripStyle.Hidden;

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    if (item.OwnerItem == null)
                    {
                        // عنصر رئيسي
                        menuItem.AutoSize = false;
                        menuItem.Size = new Size(250, 80);
                        menuItem.TextImageRelation = TextImageRelation.ImageBeforeText;
                        menuItem.ImageAlign = ContentAlignment.MiddleLeft;
                        menuItem.TextAlign = ContentAlignment.MiddleRight;
                        menuItem.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                    }

                    // تعديل العناصر المنسدلة داخل نفس الـ foreach
                    foreach (ToolStripItem dropItem in menuItem.DropDownItems)
                    {
                        if (dropItem is ToolStripMenuItem dropMenuItem)
                        {
                            dropMenuItem.AutoSize = true;
                            dropMenuItem.ImageScaling = ToolStripItemImageScaling.None; // منع التكبير
                            dropMenuItem.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                            dropMenuItem.Padding = new Padding(5, 2, 5, 2);

                            if (dropMenuItem.Image != null)
                                dropMenuItem.Image = new Bitmap(dropMenuItem.Image, new Size(24, 24));
                        }
                    }
                }
            }



        }

        private void pnlPeople_Paint(object sender, PaintEventArgs e)
        {

        }
        private void GetPeopleMain()
        {
            Form frm = new PeopleMain();
            frm.ShowDialog();
        }
        private void GetUsersMain()
        {
            Form frm = new Users.UsersMain();
            frm.ShowDialog();
        }
        private void PeopleMainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetPeopleMain();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetUsersMain();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new UserInfoForm(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ChangePasswordForm(clsGlobal.CurrentUser);
            frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ApplicationTypesForm();
            frm.ShowDialog();
        }

        private void manageTestsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ListTestTypes();
            frm.ShowDialog();
        }

        private void manageApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new LocalApplicationsForm();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new NewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new DriversList();
            frm.ShowDialog();
        }

        private void newInternationalLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new NewInternationalDrivingLicense();
            frm.ShowDialog();
        }

        private void internationalDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new InternationalLicenses();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new RenewLicenseApplication();
            frm.ShowDialog();
        }

        private void replacmentForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ReplacementForDamagedOrLostLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new DetainLicense();
            frm.ShowDialog();
        }

        private void manageDetainLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new DetainedLicenses();
            frm.ShowDialog();
            //MMMM
        }
    }
}
