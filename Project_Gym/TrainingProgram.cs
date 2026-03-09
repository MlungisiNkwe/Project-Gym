using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Gym
{
    internal class TrainingProgram
    {
        private int programID;
        private string programName;
        private string programDescription;
        private string instructor;
        private string schedule;
        private string capacity;
        private string duration;

        public TrainingProgram()
        {

        }
        public TrainingProgram(int programID, string programName, string programDescription, string instructor, string schedule, string capacity, string duration)
        {
            this.ProgramID = programID;
            this.ProgramName = programName;
            this.ProgramDescription = programDescription;
            this.Instructor = instructor;
            this.Schedule = schedule;
            this.Capacity = capacity;
            this.Duration = duration;
        }


        public int ProgramID { get => programID; set => programID = value; }
        public string ProgramName { get => programName; set => programName = value; }
        public string ProgramDescription { get => programDescription; set => programDescription = value; }
        public string Instructor { get => instructor; set => instructor = value; }
        public string Schedule { get => schedule; set => schedule = value; }
        public string Capacity { get => capacity; set => capacity = value; }
        public string Duration { get => duration; set => duration = value; }
    }
}
