using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Gym
{
    public partial class frmSearch : Form
    {
        public frmSearch()
        {
            InitializeComponent();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Member member = new Member();
            member.FirstName = txtFirstName.Text;
            
            DataHandler handler = new DataHandler();
            search_dataGridView1.DataSource = handler.Search(member.FirstName);

            frmSearch s = new frmSearch();
            s.Show();

        }

        private void btnSearchExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
