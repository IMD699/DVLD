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
    public partial class EditTestTypes : Form
    {
        public EditTestTypes(int ID)
        {
            _ID = ID;
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int _ID;
        clsTestType TestType = new clsTestType();

        bool CheckValues()
        {
            if (!string.IsNullOrWhiteSpace(tbTitle.Text) && !string.IsNullOrWhiteSpace(tbFees.Text) && !string.IsNullOrWhiteSpace(tbDiscription.Text))
                return true;
            else
                return false;
        }
        private void EditTestTypes_Load(object sender, EventArgs e)
        {
            TestType = clsTestType.Find(_ID);
            lbID.Text = _ID.ToString();
            tbTitle.Text = TestType.TestTypeTitle;
            tbFees.Text = TestType.TestTypeFees.ToString();
            tbDiscription.Text = TestType.TestTypeDescription;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (CheckValues())
            {
                TestType = new clsTestType(_ID, tbTitle.Text, tbDiscription.Text, int.Parse(tbFees.Text));
                if (TestType.Save())
                    MessageBox.Show("Test Type Updated Succesfully", "Done");
                else
                    MessageBox.Show("Test Type Updated Succesfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please Fill All the Blanks", "Done", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
