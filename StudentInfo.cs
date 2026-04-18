using System.Xml.Linq;
using Microsoft.VisualBasic.Devices;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public class StudentInfo
        {
            private string studentId;
            private string lastName;
            private string firstName;

            
            public string StudentId
            {
                get => studentId;
                set => studentId = value;
            }

            public string LastName
            {
                get => lastName;
                set => lastName = value;
            }

            public string FirstName
            {
                get => firstName;
                set => firstName = value;
            }

           
            public StudentInfo()
            {
                studentId = string.Empty;
                lastName = string.Empty;
                firstName = string.Empty;
            }

            
            public StudentInfo(string studentId, string lastName, string firstName)
            {
                this.studentId = studentId;
                this.lastName = lastName;
                this.firstName = firstName;
            }
        }
public frmStudentInfo()
        {
            InitializeComponent();


        }

        private void frmStudentInfo_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string studentId = StudentIDtxt.Text.Trim();
            string lastName = LastNametxt.Text.Trim();
            string firstName = FirstNametxt.Text.Trim();

           
            StudentInfo student = new StudentInfo(studentId, lastName, firstName);

           
            StudentList.Items.Add(student.StudentId);
            StudentlastnameList.Items.Add(student.LastName);
            FirstNameList.Items.Add(student.FirstName);

            
            StudentIDtxt.Clear();
            LastNametxt.Clear();
            FirstNametxt.Clear();
        }
    }
}
        
         

       
        
    

