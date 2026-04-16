using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class AddEditersonForm : Form
    {
        
        public AddEditersonForm()
        {
            InitializeComponent();
            
            AddEditPerson.ID(-1);
            
        }


        public AddEditersonForm(int ID)
        {
           
            InitializeComponent();
            AddEditPerson.ID(ID);
           
        }
        private void addNewPerson1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
