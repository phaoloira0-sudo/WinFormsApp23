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
    public partial class Form6 : Form
    {
        int i = 0;
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Start timer
            timer1.Interval = 100; // smoother and slower than 10ms
            timer1.Start();

            // Set label backgrounds transparent
            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            

            // Initial label setup
            label1.Text = "Loading...";
          

            // Initialize progress bar
            progressBar1.Value = 0;


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Interval = 10;

            // Increment progress bar
            if (progressBar1.Value < 100)
            {
                progressBar1.Increment(1);
                label2.Text = $"{progressBar1.Value}%";
            }
            else
            {
                timer1.Stop();
               
                

                // Wait a bit to show the text
                System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                delayTimer.Interval = 500; // half a second
                delayTimer.Tick += (s, args) =>
                {
                    delayTimer.Stop();
                    delayTimer.Dispose();

                    // Open Form1 after loading is done
                    Form1 mainForm = new Form1();
                    mainForm.Show();

                    this.Hide();
                };
                delayTimer.Start();
            }
        }
    }
}
