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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {




            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.White;

            dataGridView1.Columns.Add("Lastname", "Lastname");
            dataGridView1.Columns.Add("Firstname", "Firstname");
            dataGridView1.Columns.Add("MiddleInitial", "M.I.");
            dataGridView1.Columns.Add("Age", "Age");
            dataGridView1.Columns.Add("Occupation", "Occupation");
            dataGridView1.Columns.Add("Employee ID", "Employee ID");




            for (int i = 0; i < Registrationform.Firstname.Count; i++)
            {

                string lastname = Registrationform.Lastname[i];
                string firstname = Registrationform.Firstname[i];
                string middleInitial = Registrationform.Middleinitial[i];
                int age = Registrationform.Age[i];
                string occupation = Registrationform.Occupation[i];
                int EmployeeId = Registrationform.EmployeeID[i];

                // Add a single row with all details
                dataGridView1.Rows.Add(
                            lastname,
                            firstname,
                            middleInitial,
                            age,
                            occupation,
                            EmployeeId

                );

            }
           



        }

        private void label2_Click(object sender, EventArgs e)
        {
            adminhomepage admin1 = new adminhomepage();
            admin1.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            dataGridView1.ReadOnly = false;           // allow editing
            dataGridView1.AllowUserToAddRows = false; // no empty row at the bottom
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridView1.SelectedRows[0].Index;

                // Optional: remove from Registrationform lists too
                Registrationform.Lastname.RemoveAt(selectedIndex);
                Registrationform.Firstname.RemoveAt(selectedIndex);
                Registrationform.Middleinitial.RemoveAt(selectedIndex);
                Registrationform.Age.RemoveAt(selectedIndex);
                Registrationform.Occupation.RemoveAt(selectedIndex);
                Registrationform.EmployeeID.RemoveAt(selectedIndex);

                // Remove from DataGridView
                dataGridView1.Rows.RemoveAt(selectedIndex);

                MessageBox.Show("Row deleted successfully!");
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }




        }
    }
}
