namespace AccountRegistration
{
    partial class FrmRegistration

    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtStudentNo = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtMiddleName = new TextBox();
            txtAge = new TextBox();
            txtContactNo = new TextBox();
            txtAddress = new TextBox();
            btnNext = new Button();
            cbProgram = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(93, 42);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "Student No. :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(333, 126);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(250, 42);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 2;
            label3.Text = "Program :";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(93, 103);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 3;
            label4.Text = "Last Name :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(245, 103);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 4;
            label5.Text = "First Name :";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(398, 103);
            label6.Name = "label6";
            label6.Size = new Size(85, 15);
            label6.TabIndex = 5;
            label6.Text = "Middle Name :";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(93, 172);
            label7.Name = "label7";
            label7.Size = new Size(34, 15);
            label7.TabIndex = 6;
            label7.Text = "Age :";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(245, 172);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 7;
            label8.Text = "Contact no. :";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(93, 242);
            label9.Name = "label9";
            label9.Size = new Size(55, 15);
            label9.TabIndex = 8;
            label9.Text = "Address :";
            label9.Click += label9_Click;
            // 
            // txtStudentNo
            // 
            txtStudentNo.Location = new Point(93, 60);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(151, 23);
            txtStudentNo.TabIndex = 9;
            txtStudentNo.TextChanged += txtStudentNum_TextChanged;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(93, 126);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(151, 23);
            txtLastName.TabIndex = 11;
            txtLastName.TextChanged += textBox3_TextChanged;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(250, 126);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(145, 23);
            txtFirstName.TabIndex = 12;
            txtFirstName.TextChanged += textBox4_TextChanged_1;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(401, 126);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(136, 23);
            txtMiddleName.TabIndex = 13;
            txtMiddleName.TextChanged += textBox5_TextChanged;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(93, 190);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(151, 23);
            txtAge.TabIndex = 14;
            txtAge.TextChanged += textBox6_TextChanged;
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(250, 190);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(145, 23);
            txtContactNo.TabIndex = 15;
            txtContactNo.TextChanged += textBox7_TextChanged_1;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(93, 260);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(302, 106);
            txtAddress.TabIndex = 16;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(205, 385);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(222, 46);
            btnNext.TabIndex = 17;
            btnNext.Text = "Next ";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += button1_Click;
            // 
            // cbProgram
            // 
            cbProgram.FormattingEnabled = true;
            cbProgram.Items.AddRange(new object[] { "BS Information Technology", "BS Computer Science", "BS Information Systems", "BS Business Administration", "BS Hospitality Management", "BS Tourism Management", "BS Accountancy", "BS Accounting Information System", "BS Office Administration", "BS Psychology", "BS Education", "BS Multimedia Arts", "BS Entertainment and Multimedia Computing" });
            cbProgram.Location = new Point(250, 60);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(145, 23);
            cbProgram.TabIndex = 18;
            // 
            // FrmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(642, 479);
            Controls.Add(cbProgram);
            Controls.Add(btnNext);
            Controls.Add(txtAddress);
            Controls.Add(txtContactNo);
            Controls.Add(txtAge);
            Controls.Add(txtMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtStudentNo);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmRegistration";
            Text = "FrmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtStudentNo;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtAge;
        private TextBox txtContactNo;
        private TextBox txtAddress;
        private Button btnNext;
        private ComboBox cbProgram;
    }
}
