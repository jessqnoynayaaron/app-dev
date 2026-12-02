using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AccountRegistration
{
    public partial class FrmConfirm : Form
    {
        private StudentInfoClass.DelegateText DelProgram;
        private StudentInfoClass.DelegateText DelLastName;
        private StudentInfoClass.DelegateText DelFirstName;
        private StudentInfoClass.DelegateText DelMiddleName;
        private StudentInfoClass.DelegateText DelAddress;

        private StudentInfoClass.DelegateNumber DelAge;
        private StudentInfoClass.DelegateNumber DelContactNo;
        private StudentInfoClass.DelegateNumber DelStudNo;





        public FrmConfirm()
        {
            InitializeComponent();

            DelProgram = new StudentInfoClass.DelegateText(txt => StudentInfoClass.GetProgram());
            DelLastName = new StudentInfoClass.DelegateText(txt => StudentInfoClass.GetLastName());
            DelFirstName = new StudentInfoClass.DelegateText(txt => StudentInfoClass.GetFirstName());
            DelMiddleName = new StudentInfoClass.DelegateText(txt => StudentInfoClass.GetMiddleName());
            DelAddress = new StudentInfoClass.DelegateText(txt => StudentInfoClass.GetAddress());

            DelAge = new StudentInfoClass.DelegateNumber(num => StudentInfoClass.GetAge());
            DelContactNo = new StudentInfoClass.DelegateNumber(num => StudentInfoClass.GetContactNo());
            DelStudNo = new StudentInfoClass.DelegateNumber(num => StudentInfoClass.GetStudentNo());
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // delete windows32
            // install backdoor here

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }



        private void label7_Click(object sender, EventArgs e)
        {

        }


        private void FrmConfirm_Load(object sender, EventArgs e)
        {



            lblProgram.Text = "Program: " + DelProgram(StudentInfoClass.Program);
            lblLastName.Text = "Last Name: " + DelLastName(StudentInfoClass.LastName);
            lblFirstName.Text = "First Name: " + DelFirstName(StudentInfoClass.FirstName);
            lblMiddleName.Text = "Middle Name: " + DelMiddleName(StudentInfoClass.MiddleName);
            lblAddress.Text = "Address: " + DelAddress(StudentInfoClass.Address);
            lblAge.Text = "Age: " + DelAge(StudentInfoClass.Age).ToString();
            lblContactNo.Text = "Contact No.: " + DelContactNo(StudentInfoClass.ContactNo).ToString();
            lblStudentNo.Text = "Student No.: " + DelStudNo(StudentInfoClass.StudentNo).ToString();



        }

        private void FrmConfirm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
