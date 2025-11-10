using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp23
{
    public partial class Records : Form
    {
        public Records()
        {
            InitializeComponent();
        }

        private void Records_Load(object sender, EventArgs e)
        {
            TimeInRecords.Text = "View Time In Records";
            TimeOutRecords.Text = "View Time Out Records";
            back.Text = "<Back";
            label1.Text = "";
        }

        private void back_Click(object sender, EventArgs e)
        {
            adminhomepage admin1 = new adminhomepage();
            admin1.Show();
            Hide();

        }

        private void TimeInRecords_Click(object sender, EventArgs e)
        {
            label1.Text = "Time In Records";

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            // Add columns
            dataGridView1.Columns.Add("Lastname", "Lastname");
            dataGridView1.Columns.Add("Firstname", "Firstname");
            dataGridView1.Columns.Add("MiddleInitial", "M.I.");
            dataGridView1.Columns.Add("Age", "Age");
            dataGridView1.Columns.Add("Occupation", "Occupation");
            dataGridView1.Columns.Add("Time", "Time");
            dataGridView1.Columns.Add("Date", "Date");

            // Example data — replace with your actual variables or data source

            for (int i =0; i<Employerhomepage.Firstname3.Count;i++) {
                if (Employerhomepage.IsTimedIn3[i] == true)
                {
                    string lastname = Employerhomepage.Lastname3[i];
                    string firstname = Employerhomepage.Firstname3[i];
                    string middleInitial = Employerhomepage.Middleinitial3[i];
                    int age = Employerhomepage.Age3[i];
                    string occupation = Employerhomepage.Occupation3[i];
                    string currentTime = Employerhomepage.time3[i];
                    string currentDate = Employerhomepage.date3[i];

                    // Add a single row with all details
                    dataGridView1.Rows.Add(
                        lastname,
                        firstname,
                        middleInitial,
                        age,
                        occupation,
                        currentTime,
                        currentDate
                    );
                }
            }


        }

        private void TimeOutRecords_Click(object sender, EventArgs e)
        {//ASSING TIME OUT RECORDS TO DATAGRIDVIEW
            label1.Text = "Time Out Records";

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            // Add columns
            dataGridView1.Columns.Add("Lastname", "Lastname");
            dataGridView1.Columns.Add("Firstname", "Firstname");
            dataGridView1.Columns.Add("MiddleInitial", "M.I.");
            dataGridView1.Columns.Add("Age", "Age");
            dataGridView1.Columns.Add("Occupation", "Occupation");
            dataGridView1.Columns.Add("Time", "Time");
            dataGridView1.Columns.Add("Date", "Date");

            // Example data — replace with your actual variables or data source

            for (int i = 0; i < Employerhomepage.Firstname3.Count; i++)
            {
                if(Employerhomepage.IsTimedIn3[i] == false)
                {
                  
                

                string lastname = Employerhomepage.Lastname3[i];
                string firstname = Employerhomepage.Firstname3[i];
                string middleInitial = Employerhomepage.Middleinitial3[i];
                int age = Employerhomepage.Age3[i];
                string occupation = Employerhomepage.Occupation3[i];
                string currentTime = Employerhomepage.time3[i];
                string currentDate = Employerhomepage.date3[i];

                // Add a single row with all details
                dataGridView1.Rows.Add(
                    lastname,
                    firstname,
                    middleInitial,
                    age,
                    occupation,
                    currentTime,
                    currentDate
                );
                }




            }
        }
    }
}
