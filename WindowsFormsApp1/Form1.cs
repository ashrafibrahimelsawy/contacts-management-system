using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BuisniesLayer;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void _RefreshDgvList()
        {
            DGVAllContacs.DataSource = ClsContact.listContacts() ;
            
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshDgvList();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void Edit_Click(object sender, EventArgs e)
        {
            EidtContactsForm EditForm = new EidtContactsForm((int)DGVAllContacs.CurrentRow.Cells[0].Value);
            EditForm.ShowDialog();
            _RefreshDgvList();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            ClsContact.Delete((int)DGVAllContacs.CurrentRow.Cells[0].Value);
            DGVAllContacs.DataSource = ClsContact.listContacts();
        }

        private void AddContactbtn_Click(object sender, EventArgs e)
        {
            EidtContactsForm EditForm = new EidtContactsForm(-1);
            EditForm.ShowDialog();
            _RefreshDgvList();
        }
    }
}
