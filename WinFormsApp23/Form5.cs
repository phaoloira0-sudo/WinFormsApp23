using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp23
{
    public partial class Registrationform : Form
    {
        public static List<string> Firstname = new List<string>();
        public static List<string> Lastname = new List<string>();
        public static List<string> Middleinitial = new List<string>();
        public static List<int> Age = new List<int>();
        public static List<int> EmployeeID = new List<int>();
        public static List<string> Occupation = new List<string>();
        public static List<bool> IsTimedIn = new List<bool>();
        




        public Registrationform()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            Back.Text = "<Back";
            label1.Text = "Lastname";
            label2.Text = "Firstname";
            label3.Text = "M.I (Optional)";
            label4.Text = "Age";
            label5.Text = "Employee Id";
            label6.Text = "Confirm Employee Id";
            label7.Text = "Employee Registration";
            registerbutton.Text = "Register";

            if (checkBox1.Checked == true)
            {

                textBox5.UseSystemPasswordChar = false;


            }
            else
            {

                textBox5.UseSystemPasswordChar = true;

            }
            if (checkBox2.Checked == true)
            {

                textBox6.UseSystemPasswordChar = false;


            }
            else
            {

                textBox6.UseSystemPasswordChar = true;

            }

            string[] jobs = { "CEO", "Financial Mananger", "Product Mananger", "Marketing Director", "Director", "Office Regular Employee", "Security", "Cleaning service" };
            comboBox1.Text = "---Types Of Jobs---";


            for (int i = 0; i < jobs.Length; i++)
            {
                comboBox1.Items.Add(jobs[i]);
            }

        }

        private void Back_Click(object sender, EventArgs e)
        {
            adminhomepage adminhomepage = new adminhomepage();
            adminhomepage.Show();
            Hide();
        }

        private void registerbutton_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "---Types Of Jobs---") {

                comboBox1.Text = "";
            
            }

            string lastname = textBox1.Text.Trim();
            string firstname = textBox2.Text.Trim();
            string middleInitial = textBox3.Text.Trim();
            string ageText = textBox4.Text.Trim();
            string empIdText = textBox5.Text.Trim();
            string confirmEmpIdText = textBox6.Text.Trim();

            // Check empty fields
            if (string.IsNullOrWhiteSpace(lastname) ||
                string.IsNullOrWhiteSpace(firstname) ||
                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(empIdText) ||
                string.IsNullOrWhiteSpace(confirmEmpIdText) ||
                string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please fill out all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate Age
            if (!int.TryParse(ageText, out int age))
            { 
                MessageBox.Show("Age must be a valid number.", "Invalid Age", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

                
            }
            if(int.TryParse(ageText, out int ag1))
            {
                if (age < 18 || age > 65)
                {
                    MessageBox.Show("Age must be between 18 and 65.", "Invalid Age", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
           
    

                // Validate Employee ID
                if (!int.TryParse(empIdText, out int empId))
            {
                MessageBox.Show("Employee ID must be a valid number.", "Invalid Employee ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm Employee ID match
            if (empIdText != confirmEmpIdText)
            {
                MessageBox.Show("Employee ID and Confirm Employee ID do not match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ❌ Check if Employee ID already exists
            if (EmployeeID.Contains(empId))
            {
                MessageBox.Show("This Employee ID is already registered. Please use another one.", "Duplicate Employee ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ If all validations pass, add Employee ID to the list



            Lastname.Add(lastname);
            Firstname.Add(firstname);
            Middleinitial.Add(middleInitial);
            Age.Add(Convert.ToInt32(ageText));
            EmployeeID.Add(empId);
            Occupation.Add(comboBox1.Text);
            IsTimedIn.Add(false);




            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);



            
           
            adminhomepage f1 =new adminhomepage();
            f1.Show();
            Hide();
















        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox5.Text, out int parsedtext5))
            {
                textBox5.ForeColor = Color.Red;
            }
            else
            {

                textBox5.ForeColor = Color.Black;

            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                textBox5.UseSystemPasswordChar = false;


            }
            else
            {

                textBox5.UseSystemPasswordChar = true;

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {

                textBox6.UseSystemPasswordChar = false;


            }
            else
            {

                textBox6.UseSystemPasswordChar = true;

            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

            if (textBox6.Text != textBox5.Text)
            {

                textBox6.ForeColor = Color.Red;


            }
            else {

                textBox6.ForeColor = Color.Black;
            }


        }
    }
}
