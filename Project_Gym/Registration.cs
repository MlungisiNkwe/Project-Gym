using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Gym
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        DataHandler handler = new DataHandler();
        Member member = new Member();
        
        private void btnRegister_Click(object sender, EventArgs e)
        {
            member.FirstName = txtFirstName.Text;
            member.LastName = txtLastName.Text;
            member.DateOfBirth = txtDateOfBirth.Text;
            member.Gender = txtGender.Text;
            member.PhoneNumber = txtPhoneNumber.Text;
            member.Addres = txtGender.Text;
            member.TrainingProgram = txtTrainingProgram.Text;
            member.MemberShipStart = txtMemberStartDate.Text;
            member.MemberShipEnd = txtMembershipEndDate.Text;
            
            handler.Register(member.FirstName, member.LastName, member.DateOfBirth, member.Gender, member.PhoneNumber, member.Addres, member.TrainingProgram, member.MemberShipStart, member.MemberShipEnd);

            txtFirstName.Clear();
            txtLastName.Clear();
            txtDateOfBirth.Clear();
            txtGender.Clear();
            txtPhoneNumber.Clear();
            txtTrainingProgram.Clear();
            txtMemberStartDate.Clear();
            txtMembershipEndDate.Clear();

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            member.FirstName = txtFirstName.Text;
            member.LastName = txtLastName.Text;
            member.DateOfBirth = txtDateOfBirth.Text;
            member.Gender = txtGender.Text;
            member.PhoneNumber = txtPhoneNumber.Text;
            member.Addres = txtGender.Text;
            member.TrainingProgram = txtTrainingProgram.Text;
            member.MemberShipStart = txtMemberStartDate.Text;
            member.MemberShipEnd = txtMembershipEndDate.Text;

            handler.Update(member.FirstName, member.LastName, member.DateOfBirth, member.Gender, member.PhoneNumber, member.Addres, member.TrainingProgram, member.MemberShipStart, member.MemberShipEnd);

            txtFirstName.Clear();
            txtLastName.Clear();
            txtDateOfBirth.Clear();
            txtGender.Clear();
            txtPhoneNumber.Clear();
            txtTrainingProgram.Clear();
            txtMemberStartDate.Clear();
            txtMembershipEndDate.Clear();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            member.FirstName = txtFirstName.Text;
            member.LastName = txtLastName.Text;
            member.DateOfBirth = txtDateOfBirth.Text;
            member.Gender = txtGender.Text;
            member.PhoneNumber = txtPhoneNumber.Text;
            member.Addres = txtGender.Text;
            member.TrainingProgram = txtTrainingProgram.Text;
            member.MemberShipStart = txtMemberStartDate.Text;
            member.MemberShipEnd = txtMembershipEndDate.Text;
            //, string lastName, string dateOfBirth, string gender, string phoneNumber, string addres, string trainingProgram, string memberShipStart, string memberShipEnd
            handler.Delete(member.FirstName);

            txtFirstName.Clear();
            txtLastName.Clear();
            txtDateOfBirth.Clear();
            txtGender.Clear();
            txtPhoneNumber.Clear();
            txtTrainingProgram.Clear();
            txtMemberStartDate.Clear();
            txtMembershipEndDate.Clear();
        }
        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit (0);
        }
    }
}
