namespace WinFormsApp23
{
    public partial class Form1 : Form
    {
        public static bool IsAdmin;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = Color.White;
            label1.Text = "Admin Username";
            label2.Text = "Admin Password";
            label1.ForeColor = Color.White;
            label1.BackColor = Color.Transparent;
            label2.ForeColor = Color.White;
            label2.BackColor = Color.Transparent;
            button1.Text = "Admin Login";
            button2.Text = "Employer Login";


            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }

        }

        private void Admin_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Phaolo" && textBox2.Text == "1234")
            {
                adminhomepage admin1 = new adminhomepage();
                admin1.Show();
                Hide();
                IsAdmin = true;
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Account restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();


            }

        }

        private void Employer_Click(object sender, EventArgs e)
        {
           
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Phaolo" && textBox2.Text == "1234")
            {
                adminhomepage admin1 = new adminhomepage();
                admin1.Show();
                Hide();
                IsAdmin = true;
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Account restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IsAdmin = false;
            Employerhomepage employer1 = new Employerhomepage();
            employer1.Show();
            Hide();
        }
    }
}
