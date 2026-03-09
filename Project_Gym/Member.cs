using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Gym
{
    internal class Member
    {
        private int memberID;
        private string firstName;
        private string lastName;
        private string dateOfBirth;
        private string gender;
        private string phoneNumber;
        private string addres;
        private string trainingProgram;
        private string memberShipStart;
        private string memberShipEnd;

        public Member()
        {

        }

        public Member(int memberID, string firstName, string lastName, string dateOfBirth, string gender, string phoneNumber, string addres, string trainingProgram, string memberShipStart, string memberShipEnd)
        {
            this.memberID = memberID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.dateOfBirth = dateOfBirth;
            this.gender = gender;
            this.phoneNumber = phoneNumber;
            this.addres = addres;
            this.trainingProgram = trainingProgram;
            this.memberShipStart = memberShipStart;
            this.memberShipEnd = memberShipEnd;
        }

        public int MemberID { get => memberID; set => memberID = value; }
        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }
        public string Gender { get => gender; set => gender = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string Addres { get => addres; set => addres = value; }
        public string TrainingProgram { get => trainingProgram; set => trainingProgram = value; }
        public string MemberShipStart { get => memberShipStart; set => memberShipStart = value; }
        public string MemberShipEnd { get => memberShipEnd; set => memberShipEnd = value; }
    }
}
