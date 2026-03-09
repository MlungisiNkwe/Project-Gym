using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Gym
{
    internal class DataHandler
    {
        
        public DataHandler() { }

        static string conn = @"Data Source = OREOSWITHOROS\MSSQLSERVER01; Initial Catalog = myGymDB ; Integrated Security = SSPI";

        SqlConnection con;
        SqlCommand command;
        SqlDataAdapter adapt;

        //method to Register new members into the database myGymDB
        public void Register(string firstName, string lastName, string dateOfBirth, string gender, string phoneNumber, string addres, string trainingProgram, string memberShipStart, string memberShipEnd)
        {
            string query = $"INSERT INTO tblMembers VALUES ('{firstName}', '{lastName}', '{dateOfBirth}', '{gender}' , '{phoneNumber}' , '{addres}' , '{trainingProgram}' , '{memberShipStart}' , '{memberShipEnd}')";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {
                command.ExecuteNonQuery();
                MessageBox.Show("Member details saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Member details not saved successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void Register(int programID, string programName, string programDescription, string instructor, string schedule, string capacity, string duration)
        {
            string query = $"INSERT INTO tblCTPM VALUES ('{programID}', '{programName}', '{programDescription}', '{instructor}' , '{schedule}' , '{capacity}' , '{duration}')";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {
                command.ExecuteNonQuery();
                MessageBox.Show("CTPM details saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CTPM details were not saved successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        //method to Update members' details in the database
        public void Update(string firstName, string lastName, string dateOfBirth, string gender, string phoneNumber, string addres, string trainingProgram, string memberShipStart, string memberShipEnd)
        {
            string query = $"UPDATE tblMembers SET [FirstName] = '{firstName}',[LastName] '{lastName}',[DateOfBirth] '{dateOfBirth}' ,[Gender] '{gender}' ,[PhoneNumber] '{phoneNumber}' ,[Addres] '{addres}' ,[TrainingProgram] '{trainingProgram}' ,[MemberShipStart] '{memberShipStart}' ,[MemberShipEnd] '{memberShipEnd} WHERE [FirstName] = '{firstName}' ";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {
                command.ExecuteNonQuery();
                MessageBox.Show("Member details updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Member details did not update successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        public void Update(int programID, string programName, string programDescription, string instructor, string schedule, string capacity, string duration)
        {
            string query = $"INSERT INTO tblCTPM VALUES ('{programID}', '{programName}', '{programDescription}', '{instructor}' , '{schedule}' , '{capacity}' , '{duration}')";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {
                command.ExecuteNonQuery();
                MessageBox.Show("CTPM details saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CTPM details were not saved successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        //method to Delete members' details in the database
        public void Delete(string firstName)
        {
            //DELETE FROM (tableName) WHERE (condition) ='Alfreds Futterkiste';
            string query = $"DELETE FROM tblMembers WHERE FirstName= '{firstName}'";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {

                command.ExecuteNonQuery();
                MessageBox.Show("Member details removed successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Member details were not removed successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void Delete(int programID)
        {
            //DELETE FROM (tableName) WHERE (condition) ='Alfreds Futterkiste';
            string query = $"DELETE FROM tblCTPM WHERE ProgramID= '{programID}'";
            con = new SqlConnection(conn);
            con.Open();

            command = new SqlCommand(query, con);

            try
            {

                command.ExecuteNonQuery();
                MessageBox.Show("Member details removed successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Member details were not removed successfully. Something bad happened!" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        //method to Search for members' details in the database
        public DataTable Search(string firstName)
        {
            DataTable table = new DataTable();
            string query = $"SELECT * FROM tblMembers WHERE [FirstName] = '{firstName}'";

            con = new SqlConnection(conn);
            adapt = new SqlDataAdapter(query, con);

            adapt.Fill(table);
            return table;
        }

        internal void Delete(int programID, string programName, string programDescription, string instructor, string schedule, string capacity, string duration)
        {
            throw new NotImplementedException();
        }
    }
}
