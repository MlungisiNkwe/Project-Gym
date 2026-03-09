using System;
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
    public partial class CTPM : Form
    {
        public CTPM()
        {
            InitializeComponent();
        }

        DataHandler handler = new DataHandler();
        TrainingProgram trainingProgram = new TrainingProgram();
        

        private void btnRegister_Click(object sender, EventArgs e)
        {
            
            trainingProgram.ProgramID = int.Parse(txtProgramID.Text);
            trainingProgram.ProgramName = txtProgramName.Text;
            trainingProgram.ProgramDescription = txtDescription.Text;
            trainingProgram.Instructor = txtInstructor.Text;
            trainingProgram.Schedule = txtSchedule.Text;
            trainingProgram.Capacity = txtCapacity.Text;
            trainingProgram.Duration = txtDuration.Text;

            handler.Register(trainingProgram.ProgramID, trainingProgram.ProgramName, trainingProgram.ProgramDescription, trainingProgram.Instructor, trainingProgram.Schedule, trainingProgram.Capacity, trainingProgram.Duration);

            txtProgramID.Clear();
            txtProgramName.Clear();
            txtDescription.Clear();
            txtInstructor.Clear();
            txtSchedule.Clear();
            txtCapacity.Clear();
            txtDuration.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            trainingProgram.ProgramID = int.Parse(txtProgramID.Text);
            trainingProgram.ProgramName = txtProgramName.Text;
            trainingProgram.ProgramDescription = txtDescription.Text;
            trainingProgram.Instructor = txtInstructor.Text;
            trainingProgram.Schedule = txtSchedule.Text;
            trainingProgram.Capacity = txtCapacity.Text;
            trainingProgram.Duration = txtDuration.Text;

            handler.Update(trainingProgram.ProgramID, trainingProgram.ProgramName, trainingProgram.ProgramDescription, trainingProgram.Instructor, trainingProgram.Schedule, trainingProgram.Capacity, trainingProgram.Duration);

            txtProgramID.Clear();
            txtProgramName.Clear();
            txtDescription.Clear();
            txtInstructor.Clear();
            txtSchedule.Clear();
            txtCapacity.Clear();
            txtDuration.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            trainingProgram.ProgramID = int.Parse(txtProgramID.Text);
            trainingProgram.ProgramName = txtProgramName.Text;
            trainingProgram.ProgramDescription = txtDescription.Text;
            trainingProgram.Instructor = txtInstructor.Text;
            trainingProgram.Schedule = txtSchedule.Text;
            trainingProgram.Capacity = txtCapacity.Text;
            trainingProgram.Duration = txtDuration.Text;

            handler.Delete(trainingProgram.ProgramID, trainingProgram.ProgramName, trainingProgram.ProgramDescription, trainingProgram.Instructor, trainingProgram.Schedule, trainingProgram.Capacity, trainingProgram.Duration);

            txtProgramID.Clear();
            txtProgramName.Clear();
            txtDescription.Clear();
            txtInstructor.Clear();
            txtSchedule.Clear();
            txtCapacity.Clear();
            txtDuration.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
