namespace WinFormsApp23
{
    partial class Employerhomepage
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
            richTextBox1 = new RichTextBox();
            TimeIn = new Button();
            TimeOut = new Button();
            datelabel = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timelabel = new Label();
            Back = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            checkBox1 = new CheckBox();
            accessadminhomepage = new Label();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(372, 139);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(294, 164);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // TimeIn
            // 
            TimeIn.Location = new Point(307, 372);
            TimeIn.Name = "TimeIn";
            TimeIn.Size = new Size(170, 76);
            TimeIn.TabIndex = 1;
            TimeIn.Text = "button1";
            TimeIn.UseVisualStyleBackColor = true;
            TimeIn.Click += TimeIn_Click;
            // 
            // TimeOut
            // 
            TimeOut.Location = new Point(581, 372);
            TimeOut.Name = "TimeOut";
            TimeOut.Size = new Size(170, 76);
            TimeOut.TabIndex = 2;
            TimeOut.Text = "button2";
            TimeOut.UseVisualStyleBackColor = true;
            TimeOut.Click += TimeOut_Click;
            // 
            // datelabel
            // 
            datelabel.AutoSize = true;
            datelabel.Location = new Point(297, 0);
            datelabel.Name = "datelabel";
            datelabel.Size = new Size(38, 15);
            datelabel.TabIndex = 3;
            datelabel.Text = "label1";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // timelabel
            // 
            timelabel.AutoSize = true;
            timelabel.Location = new Point(297, 15);
            timelabel.Name = "timelabel";
            timelabel.Size = new Size(38, 15);
            timelabel.TabIndex = 4;
            timelabel.Text = "label1";
            timelabel.Click += timelabel_Click;
            // 
            // Back
            // 
            Back.AutoSize = true;
            Back.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Back.Location = new Point(12, 26);
            Back.Name = "Back";
            Back.Size = new Size(52, 21);
            Back.TabIndex = 5;
            Back.Text = "label1";
            Back.Click += Back_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(442, 343);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(170, 23);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(473, 325);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 7;
            label1.Text = "label1";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(618, 345);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // accessadminhomepage
            // 
            accessadminhomepage.AutoSize = true;
            accessadminhomepage.Location = new Point(495, 461);
            accessadminhomepage.Name = "accessadminhomepage";
            accessadminhomepage.Size = new Size(38, 15);
            accessadminhomepage.TabIndex = 9;
            accessadminhomepage.Text = "label1";
            accessadminhomepage.Click += accessadminhomepage_Click;
            // 
            // Employerhomepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1067, 652);
            Controls.Add(accessadminhomepage);
            Controls.Add(checkBox1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(Back);
            Controls.Add(timelabel);
            Controls.Add(datelabel);
            Controls.Add(TimeOut);
            Controls.Add(TimeIn);
            Controls.Add(richTextBox1);
            Name = "Employerhomepage";
            Text = "Form3";
            Load += Employerhomepage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private Button TimeIn;
        private Button TimeOut;
        private Label datelabel;
        private System.Windows.Forms.Timer timer1;
        private Label timelabel;
        private Label Back;
        private TextBox textBox1;
        private Label label1;
        private CheckBox checkBox1;
        private Label accessadminhomepage;
    }
}