namespace WinFormsApp23
{
    partial class Records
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
            dataGridView1 = new DataGridView();
            TimeInRecords = new Button();
            TimeOutRecords = new Button();
            back = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(123, 189);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(538, 146);
            dataGridView1.TabIndex = 0;
            // 
            // TimeInRecords
            // 
            TimeInRecords.Location = new Point(123, 77);
            TimeInRecords.Name = "TimeInRecords";
            TimeInRecords.Size = new Size(109, 50);
            TimeInRecords.TabIndex = 1;
            TimeInRecords.Text = "button1";
            TimeInRecords.UseVisualStyleBackColor = true;
            TimeInRecords.Click += TimeInRecords_Click;
            // 
            // TimeOutRecords
            // 
            TimeOutRecords.Location = new Point(552, 77);
            TimeOutRecords.Name = "TimeOutRecords";
            TimeOutRecords.Size = new Size(109, 50);
            TimeOutRecords.TabIndex = 2;
            TimeOutRecords.Text = "button2";
            TimeOutRecords.UseVisualStyleBackColor = true;
            TimeOutRecords.Click += TimeOutRecords_Click;
            // 
            // back
            // 
            back.AutoSize = true;
            back.Location = new Point(12, 9);
            back.Name = "back";
            back.Size = new Size(38, 15);
            back.TabIndex = 3;
            back.Text = "label1";
            back.Click += back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 154);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(back);
            Controls.Add(TimeOutRecords);
            Controls.Add(TimeInRecords);
            Controls.Add(dataGridView1);
            Name = "Records";
            Text = "Form4";
            Load += Records_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button TimeInRecords;
        private Button TimeOutRecords;
        private Label back;
        private Label label1;
    }
}