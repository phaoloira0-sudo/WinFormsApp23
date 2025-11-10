using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp23
{
    public partial class adminhomepage : Form
    {
        public static List<string> fullname2 = new List<string>();
        public static List<string> Age2 = new List<string>();
        public static List<string> Occupation2 = new List<string>();
        public static List<string> TimeUpdate2 = new List<string>();
        public static List<string> dateUpdate2 = new List<string>();

        public adminhomepage()
        {
            InitializeComponent();
        }

        private void adminhomepage_Load(object sender, EventArgs e)
        {  Registeredaccount.BackColor = Color.SteelBlue;
            Registeredaccount.ForeColor = Color.White;
            Registeredaccount.Text = "Accounts";
            Logout.BackColor = Color.SteelBlue;
            Logout.ForeColor = Color.White;
            Logout.Text = "Logout";
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            textBox4.Enabled = false;
            textBox6.Enabled = false;
            textBox5.Enabled = false;
            fullname.BackColor = Color.Transparent;
            fullname.ForeColor = Color.White;
            age.BackColor = Color.Transparent;
            age.ForeColor = Color.White;
            occupation.BackColor = Color.Transparent;
            occupation.ForeColor = Color.White;
            TimeUpdate.BackColor = Color.Transparent;
            TimeUpdate.ForeColor = Color.White;
            dateUpdate.BackColor = Color.Transparent;
            dateUpdate.ForeColor = Color.White;
            TimeOutOrTimeInUpdate.BackColor = Color.Transparent;
            TimeOutOrTimeInUpdate.ForeColor = Color.White;

            records.BackColor = Color.SteelBlue;
            records.ForeColor = Color.White;
            Registration.BackColor = Color.SteelBlue;
            Registration.ForeColor = Color.White;


            label1.BackColor = Color.Transparent;
            updatelabel.BackColor = Color.Transparent;
            datelabel.BackColor = Color.Transparent;
            timelabel.BackColor = Color.Transparent;

            // Initialize static text only once
            fullname.Text = "Fullname: ";
            age.Text = "Age: ";
            occupation.Text = "Occupation: ";
            TimeUpdate.Text = "Time Updates: ";
            dateUpdate.Text = "Date Updates: ";
            TimeOutOrTimeInUpdate.Text = "Time In/Time Out:";
            records.Text = "Records";
            Registration.Text = "Registration";

            label1.ForeColor = Color.White;
            updatelabel.Text = "Employee Attendance Update";
            updatelabel.ForeColor = Color.White;
            AccessEmployeehomepage.Text = "Employee";
            AccessEmployeehomepage.BackColor = Color.SteelBlue;
            AccessEmployeehomepage.ForeColor = Color.White;
            // Start the timer for live date/time display
            timer1.Start();

            // ✅ Check if there are any employee records first
            if (Employerhomepage.Firstname3.Count == 0)
            {
                return; // Nothing to display yet
            }

            int lastIndex = Employerhomepage.Firstname3.Count - 1;

            // ✅ Common updates for both Time In and Time Out
            textBox1.Text = $"{Employerhomepage.Firstname3[lastIndex]} " +
                             $"{Employerhomepage.Middleinitial3[Employerhomepage.Middleinitial3.Count - 1]} " +
                             $"{Employerhomepage.Lastname3[lastIndex]}";

            textBox2.Text = Employerhomepage.Age3[lastIndex].ToString();
            textBox3.Text = Employerhomepage.Occupation3[lastIndex];
            textBox4.Text = Employerhomepage.date3[lastIndex];
            textBox5.Text = Employerhomepage.time3[lastIndex];

            // ✅ Determine whether it’s Time In or Time Out
            if (Employerhomepage.buttontimeinclick)
            {
                textBox6.Text = " Time In";
            }
            else
            {
                textBox6.Text = " Time Out";
            }


            fullname2.Add(textBox1.Text);
            Age2.Add(textBox2.Text);
            Occupation2.Add(textBox3.Text);
            dateUpdate2.Add(textBox4.Text);
            TimeUpdate2.Add(textBox6.Text);





            timer1.Start();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            Hide();
        }

        private void Registration_Click(object sender, EventArgs e)
        {
            Registrationform registrationform = new Registrationform();
            registrationform.Show();
            Hide();
        }

        private void records_Click(object sender, EventArgs e)
        {
            Records rec = new Records();
            rec.Show();
            Hide();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            datelabel.Text = "Date: " + DateTime.Now.ToString("MMMM dd, yyyy");
            timelabel.Text = "Time: " + DateTime.Now.ToString("hh:mm:ss tt");




        }

        private void updatelabel_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AccessEmployeehomepage_Click(object sender, EventArgs e)
        {
            Employerhomepage emp = new Employerhomepage();
            emp.Show();
            Hide();


        }

        private void Logout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to log out?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                // Go back to login form
                Form1 loginForm = new Form1();
                loginForm.Show();

                Hide();
            }
        }

        private void Registeredaccount_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            Hide();
        }
    }
}
