using DVLD.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3.People
{
    public partial class PersonCardForm : Form
    {
        int _ID = 0;
        public PersonCardForm(int iD)
        {
            _ID = iD;
            PersonCard._ID = iD;
            InitializeComponent();
           
        }

        private void PersonCardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
