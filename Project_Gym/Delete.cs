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
    public partial class Delete : Form
    {
        public Delete()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
            Member member = new Member();
            member.FirstName = txtFirstName.Text;

            DataHandler handler = new DataHandler();
            handler.Delete(member.FirstName);

            Delete d = new Delete();
            d.Show();
        }
    }
}
