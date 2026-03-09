using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project_Gym
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            TextWriter txt = new StreamWriter("C:\\Users\\nhlan\\source\\repos\\Project_Gym\\login.txt");
            string adminPassword = "password";
            string adminUsername = "admin";
            txt.Write(txtUsername.Text);
            txt.Write(txtPassword.Text);
            txt.Close();

            if (txtUsername = Convert.ToBase64String(adminPassword)
            {
                txt.Write(txtUsername.Text);
            }
            else if (txtPassword = Convert.ToBase64String(adminUsername)
            {
                txt.Write(txtPassword);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
