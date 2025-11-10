namespace WinFormsApp23
{
    partial class adminhomepage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminhomepage));
            Registration = new Label();
            records = new Label();
            label1 = new Label();
            datelabel = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timelabel = new Label();
            updatelabel = new Label();
            fullname = new Label();
            age = new Label();
            TimeUpdate = new Label();
            TimeOutOrTimeInUpdate = new Label();
            dateUpdate = new Label();
            textBox1 = new TextBox();
            occupation = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            AccessEmployeehomepage = new Label();
            Logout = new Label();
            Registeredaccount = new Label();
            SuspendLayout();
            // 
            // Registration
            // 
            Registration.AutoSize = true;
            Registration.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic);
            Registration.Location = new Point(121, 124);
            Registration.Name = "Registration";
            Registration.Size = new Size(88, 37);
            Registration.TabIndex = 0;
            Registration.Text = "label1";
            Registration.Click += Registration_Click;
            // 
            // records
            // 
            records.AutoSize = true;
            records.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic);
            records.Location = new Point(117, 500);
            records.Name = "records";
            records.Size = new Size(90, 37);
            records.TabIndex = 2;
            records.Text = "label3";
            records.Click += records_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(556, 119);
            label1.Name = "label1";
            label1.Size = new Size(92, 40);
            label1.TabIndex = 3;
            label1.Text = "label1";
            // 
            // datelabel
            // 
            datelabel.AutoSize = true;
            datelabel.Location = new Point(355, 74);
            datelabel.Name = "datelabel";
            datelabel.Size = new Size(38, 15);
            datelabel.TabIndex = 4;
            datelabel.Text = "label3";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // timelabel
            // 
            timelabel.AutoSize = true;
            timelabel.Location = new Point(355, 108);
            timelabel.Name = "timelabel";
            timelabel.Size = new Size(38, 15);
            timelabel.TabIndex = 5;
            timelabel.Text = "label3";
            // 
            // updatelabel
            // 
            updatelabel.AutoSize = true;
            updatelabel.Font = new Font("Segoe UI", 11.25F);
            updatelabel.Location = new Point(527, 196);
            updatelabel.Name = "updatelabel";
            updatelabel.Size = new Size(50, 20);
            updatelabel.TabIndex = 6;
            updatelabel.Text = "label1";
            updatelabel.Click += updatelabel_Click;
            // 
            // fullname
            // 
            fullname.AutoSize = true;
            fullname.Font = new Font("Segoe UI", 11.25F);
            fullname.Location = new Point(355, 238);
            fullname.Name = "fullname";
            fullname.Size = new Size(50, 20);
            fullname.TabIndex = 7;
            fullname.Text = "label1";
            // 
            // age
            // 
            age.AutoSize = true;
            age.Font = new Font("Segoe UI", 11.25F);
            age.Location = new Point(741, 238);
            age.Name = "age";
            age.Size = new Size(50, 20);
            age.TabIndex = 8;
            age.Text = "label1";
            // 
            // TimeUpdate
            // 
            TimeUpdate.AutoSize = true;
            TimeUpdate.Font = new Font("Segoe UI", 11.25F);
            TimeUpdate.Location = new Point(355, 412);
            TimeUpdate.Name = "TimeUpdate";
            TimeUpdate.Size = new Size(50, 20);
            TimeUpdate.TabIndex = 10;
            TimeUpdate.Text = "label1";
            // 
            // TimeOutOrTimeInUpdate
            // 
            TimeOutOrTimeInUpdate.AutoSize = true;
            TimeOutOrTimeInUpdate.Font = new Font("Segoe UI", 11.25F);
            TimeOutOrTimeInUpdate.Location = new Point(744, 412);
            TimeOutOrTimeInUpdate.Name = "TimeOutOrTimeInUpdate";
            TimeOutOrTimeInUpdate.Size = new Size(50, 20);
            TimeOutOrTimeInUpdate.TabIndex = 11;
            TimeOutOrTimeInUpdate.Text = "label1";
            // 
            // dateUpdate
            // 
            dateUpdate.AutoSize = true;
            dateUpdate.Font = new Font("Segoe UI", 11.25F);
            dateUpdate.Location = new Point(744, 321);
            dateUpdate.Name = "dateUpdate";
            dateUpdate.Size = new Size(50, 20);
            dateUpdate.TabIndex = 12;
            dateUpdate.Text = "label1";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(355, 261);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(171, 23);
            textBox1.TabIndex = 13;
            // 
            // occupation
            // 
            occupation.AutoSize = true;
            occupation.Font = new Font("Segoe UI", 11.25F);
            occupation.Location = new Point(358, 321);
            occupation.Name = "occupation";
            occupation.Size = new Size(50, 20);
            occupation.TabIndex = 9;
            occupation.Text = "label1";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(741, 261);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(171, 23);
            textBox2.TabIndex = 14;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(355, 344);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(171, 23);
            textBox3.TabIndex = 15;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(741, 344);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(171, 23);
            textBox4.TabIndex = 16;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(355, 435);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(171, 23);
            textBox5.TabIndex = 17;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(741, 435);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(171, 23);
            textBox6.TabIndex = 18;
            // 
            // AccessEmployeehomepage
            // 
            AccessEmployeehomepage.AutoSize = true;
            AccessEmployeehomepage.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic);
            AccessEmployeehomepage.Location = new Point(119, 377);
            AccessEmployeehomepage.Name = "AccessEmployeehomepage";
            AccessEmployeehomepage.Size = new Size(90, 37);
            AccessEmployeehomepage.TabIndex = 19;
            AccessEmployeehomepage.Text = "label3";
            AccessEmployeehomepage.Click += AccessEmployeehomepage_Click;
            // 
            // Logout
            // 
            Logout.AutoSize = true;
            Logout.Font = new Font("Segoe UI", 11.25F);
            Logout.Location = new Point(974, 70);
            Logout.Name = "Logout";
            Logout.Size = new Size(50, 20);
            Logout.TabIndex = 20;
            Logout.Text = "label1";
            Logout.Click += Logout_Click;
            // 
            // Registeredaccount
            // 
            Registeredaccount.AutoSize = true;
            Registeredaccount.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic);
            Registeredaccount.Location = new Point(119, 246);
            Registeredaccount.Name = "Registeredaccount";
            Registeredaccount.Size = new Size(88, 37);
            Registeredaccount.TabIndex = 21;
            Registeredaccount.Text = "label1";
            Registeredaccount.Click += Registeredaccount_Click;
            // 
            // adminhomepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1067, 652);
            Controls.Add(Registeredaccount);
            Controls.Add(Logout);
            Controls.Add(AccessEmployeehomepage);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(dateUpdate);
            Controls.Add(TimeOutOrTimeInUpdate);
            Controls.Add(TimeUpdate);
            Controls.Add(occupation);
            Controls.Add(age);
            Controls.Add(fullname);
            Controls.Add(updatelabel);
            Controls.Add(timelabel);
            Controls.Add(datelabel);
            Controls.Add(label1);
            Controls.Add(records);
            Controls.Add(Registration);
            Name = "adminhomepage";
            Text = "Form2";
            Load += adminhomepage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Registration;
        private Label records;
        private Label label1;
        private Label datelabel;
        private System.Windows.Forms.Timer timer1;
        private Label timelabel;
        private Label updatelabel;
        private Label fullname;
        private Label age;
        private Label TimeUpdate;
        private Label TimeOutOrTimeInUpdate;
        private Label dateUpdate;
        private TextBox textBox1;
        private Label occupation;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Label AccessEmployeehomepage;
        private Label Logout;
        private Label Registeredaccount;
    }
}