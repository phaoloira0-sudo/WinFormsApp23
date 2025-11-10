using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp23
{
    public partial class Employerhomepage : Form
    {


        public static List<string> Firstname3 = new List<string>();
        public static List<string> Lastname3 = new List<string>();
        public static List<string> Middleinitial3 = new List<string>();
        public static List<int> Age3 = new List<int>();
        public static List<int> EmployeeID3 = new List<int>();
        public static List<string> Occupation3 = new List<string>();
        public static List<bool> IsTimedIn3 = new List<bool>();
        public static List<string> time3 = new List<string>();
        public static List<string> date3 = new List<string>();
        public static bool buttontimeinclick;






        public Employerhomepage()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            datelabel.Text = "Date: " + DateTime.Now.ToString("MMMM dd, yyyy");
            timelabel.Text = "Time: " + DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void Employerhomepage_Load(object sender, EventArgs e)
        {
            TimeOut.Text = "Time Out";
            TimeIn.Text = "Time In";
            Back.Text = "<Back";
            label1.Text = "Employee ID";
            richTextBox1.Enabled = false;
            checkBox1.Text = "Show Employee ID";
            accessadminhomepage.Text = "Admin Page";
            if (checkBox1.Checked == true)
            {

                textBox1.UseSystemPasswordChar = false;


            }
            else
            {

                textBox1.UseSystemPasswordChar = true;

            }




            timer1.Start();
        }

        private void timelabel_Click(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (!Form1.IsAdmin) {
                Form1 form1 = new Form1();
                form1.Show();
                Hide();
            }
            else
            {
               MessageBox.Show("Admins cannot Back.", "Access Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }    
 
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == true)
            {

                textBox1.UseSystemPasswordChar = false;


            }
            else
            {

                textBox1.UseSystemPasswordChar = true;

            }






        }

        private void TimeOut_Click(object sender, EventArgs e)
        {
            if (Form1.IsAdmin)
            {

                MessageBox.Show("Admins cannot Time In or Time Out.", "Access Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!int.TryParse(textBox1.Text, out int inputID))
            {
                MessageBox.Show("Please enter a valid numeric Employee ID!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = false;

            // 2️⃣ Loop through registered employees
            for (int i = 0; i < Registrationform.EmployeeID.Count; i++)
            {
                if (inputID == Registrationform.EmployeeID[i])
                {
                    found = true;

                    // 3️⃣ Prevent timeout without prior time-in
                    if (!Registrationform.IsTimedIn[i])
                    {
                        MessageBox.Show("You must Time In before you can Time Out!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 4️⃣ Mark user as timed out
                    Registrationform.IsTimedIn[i] = false;

                    // 5️⃣ Display details in richTextBox1
                    richTextBox1.Text =
                        " TIME OUT SUCCESSFUL\n\n" +
                        "Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n" +
                        "Time Out: " + DateTime.Now.ToString("hh:mm:ss tt") + "\n" +
                        "Name: " + Registrationform.Firstname[i] + " " + Registrationform.Middleinitial[i] + ". " + Registrationform.Lastname[i] + "\n" +
                        "Age: " + Registrationform.Age[i] + "\n" +
                        "Occupation: " + Registrationform.Occupation[i];



                    Firstname3.Add(Registrationform.Firstname[i]);
                    Lastname3.Add(Registrationform.Lastname[i]);
                    Middleinitial3.Add(Registrationform.Middleinitial[i]);
                    Age3.Add(Registrationform.Age[i]);
                    Occupation3.Add(Registrationform.Occupation[i]);
                    IsTimedIn3.Add(Registrationform.IsTimedIn[i]);
                    time3.Add(DateTime.Now.ToString("hh:mm:ss tt"));
                    date3.Add(DateTime.Now.ToString("MMMM dd, yyyy"));
                    buttontimeinclick = false;






                    // 6️⃣ Clear input and show success message
                    textBox1.Clear();
                    MessageBox.Show("Time Out recorded successfully!", "Time Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            // 7️⃣ If ID not found
            if (!found)
            {
                MessageBox.Show("Employee ID not found! Please check your ID.", "Time Out Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }






        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (!int.TryParse(textBox1.Text, out int parsedtext1))
            {
                textBox1.ForeColor = Color.Red;
            }
            else
            {

                textBox1.ForeColor = Color.Black;

            }
        }

        private void TimeIn_Click(object sender, EventArgs e)
        {
            if (Form1.IsAdmin) {
            
                 MessageBox.Show("Admins cannot Time In or Time Out.", "Access Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            
            
            // 1️⃣ Make sure the input is a valid integer
            if (!int.TryParse(textBox1.Text, out int inputID))
            {
                MessageBox.Show("Please enter a valid numeric Employee ID!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = false;

            // 2️⃣ Loop through registered employees
            for (int i = 0; i < Registrationform.EmployeeID.Count; i++)
            {
                if (inputID == Registrationform.EmployeeID[i])
                {
                    found = true;

                    // 3️⃣ Prevent double Time In
                    if (Registrationform.IsTimedIn[i])
                    {
                        MessageBox.Show("You have already timed in!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 4️⃣ Mark user as timed in
                    Registrationform.IsTimedIn[i] = true;

                    // 5️⃣ Show success details in richTextBox1
                    richTextBox1.Text =
                        "TIME IN SUCCESSFUL\n\n" +
                        "Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + "\n" +
                        "Time In: " + DateTime.Now.ToString("hh:mm:ss tt") + "\n" +
                        "Name: " + Registrationform.Firstname[i] + " " +
                                  Registrationform.Middleinitial[i] + ". " +
                                  Registrationform.Lastname[i] + "\n" +
                        "Age: " + Registrationform.Age[i] + "\n" +
                        "Occupation: " + Registrationform.Occupation[i];


                    Firstname3.Add(Registrationform.Firstname[i]);
                    Lastname3.Add(Registrationform.Lastname[i]);
                    Middleinitial3.Add(Registrationform.Middleinitial[i]);
                    Age3.Add(Registrationform.Age[i]);
                    Occupation3.Add(Registrationform.Occupation[i]);
                    IsTimedIn3.Add(Registrationform.IsTimedIn[i]);
                    time3.Add(DateTime.Now.ToString("hh:mm:ss tt"));
                    date3.Add(DateTime.Now.ToString("MMMM dd, yyyy"));
                    buttontimeinclick = true;







                    // 6️⃣ Clear input and show confirmation
                    textBox1.Clear();
                    MessageBox.Show("Time In recorded successfully!", "Time In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            // 7️⃣ If no matching ID found
            if (!found)
            {
                MessageBox.Show("Employee ID not found! Please check your ID.", "Time In Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }





        }

        private void GoToRegister_Click(object sender, EventArgs e)
        {

        }

        private void accessadminhomepage_Click(object sender, EventArgs e)
        {
            if (Form1.IsAdmin)
            {
                adminhomepage adminhomepage = new adminhomepage();
                adminhomepage.Show();
                Hide();
            }
            else { 
            
              MessageBox.Show("Access Denied. Admins only.", "Access Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

        }
    }
}
