using PeopleBusinessLayer.ApplicationTypesBusinessLayer;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp3.Applications
{
    public partial class UpdateApplicationType : Form
    {
        int _ID;
        clsApplicationType applicationType = new clsApplicationType();
        public UpdateApplicationType(int ID)
        {
            _ID = ID;
            InitializeComponent();


        }

        private void UpdateApplicationType_Load(object sender, EventArgs e)
        {
            applicationType = clsApplicationType.Find(_ID);
            lbID.Text = _ID.ToString();
            tbTitle.Text = applicationType.ApplicationTypeTitle;
            tbFees.Text = applicationType.ApplicationFees.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        bool CheckValues()
        {
            if (!string.IsNullOrWhiteSpace(tbTitle.Text) && !string.IsNullOrWhiteSpace(tbFees.Text))
                return true;
            else 
                return false;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (CheckValues())
            {
                applicationType = new clsApplicationType(_ID, tbTitle.Text, int.Parse(tbFees.Text));
                if (applicationType.Save())
                    MessageBox.Show("Application Type Updated Succesfully", "Done");
                else
                    MessageBox.Show("Application Type Updated Succesfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please Fill All the Blanks", "Done", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
