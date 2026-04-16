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

namespace WindowsFormsApp3
{
    public partial class frmParent : Form
    {
        public static DataTable _DataSource = new DataTable();
        public string _ImagePath;
        public string _Title;
      
        public frmParent(DataTable DataSource , string ImagePath , string Title)
        {
            _DataSource = DataSource;
            InitializeComponent();
            this.Load += frmParent_Load;
            this.Resize += frmParent_Resize;
           
            _ImagePath = ImagePath;
            _Title = Title;
        }
        public void FiltersSet()
        {

        }
        public frmParent()
        {
            InitializeComponent();

        }
        private void RefreshList()
        {
            dataGridView1.DataSource = _DataSource;

            pbImage.ImageLocation = _ImagePath;
            lbTitle.Text = _Title;
           

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.Margin = new Padding(0);
            CenterDataGridView();
            lbRecords.Text = dataGridView1.RowCount.ToString();
        }

        private void CenterDataGridView()
        {
            dataGridView1.Left = (this.ClientSize.Width - dataGridView1.Width) / 2;
            dataGridView1.Top = (this.ClientSize.Height - dataGridView1.Height) / 2;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmParent_Load(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void frmParent_Resize(object sender, EventArgs e)
        {

        }
    }
}
