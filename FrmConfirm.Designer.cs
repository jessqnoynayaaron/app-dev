namespace AccountRegistration
{
    partial class FrmConfirm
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
            lblProgram = new Label();
            lblStudentNo = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            lblMiddleName = new Label();
            lblContactNo = new Label();
            lblAddress = new Label();
            btnConfirm = new Button();
            lblAge = new Label();
            SuspendLayout();
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Location = new Point(49, 68);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(56, 15);
            lblProgram.TabIndex = 0;
            lblProgram.Text = "Program:";
            lblProgram.Click += label1_Click;
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.Location = new Point(49, 41);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(76, 15);
            lblStudentNo.TabIndex = 1;
            lblStudentNo.Text = "Student No. :";
            lblStudentNo.Click += label2_Click;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(49, 92);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name:";
            lblLastName.Click += label3_Click;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(49, 118);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name:";
            lblFirstName.Click += label4_Click;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(49, 147);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(82, 15);
            lblMiddleName.TabIndex = 4;
            lblMiddleName.Text = "Middle Name:";
            lblMiddleName.Click += label5_Click;
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Location = new Point(49, 195);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(77, 15);
            lblContactNo.TabIndex = 5;
            lblContactNo.Text = "Contact No. :";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(49, 219);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(55, 15);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Address: ";
            lblAddress.Click += label7_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(49, 250);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 23);
            btnConfirm.TabIndex = 7;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += button1_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(49, 171);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 8;
            lblAge.Text = "Age:";
            // 
            // FrmConfirm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(485, 369);
            Controls.Add(lblAge);
            Controls.Add(btnConfirm);
            Controls.Add(lblAddress);
            Controls.Add(lblContactNo);
            Controls.Add(lblMiddleName);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblStudentNo);
            Controls.Add(lblProgram);
            Name = "FrmConfirm";
            Text = "FrmConfirm";
            FormClosing += FrmConfirm_FormClosing;
            Load += FrmConfirm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProgram;
        private Label lblStudentNo;
        private Label lblLastName;
        private Label lblFirstName;
        private Label lblMiddleName;
        private Label lblContactNo;
        private Label lblAddress;
        private Button btnConfirm;
        private Label lblAge;
    }
}