namespace Student_Data
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Get Data
            string importFile = "@\"C:\\Users\\Alexa\\OneDrive\\Desktop\\Tafe Cert 4 IT\\Semester 1 2025\\Tuesday Object Oriented Programming\\Student_Marks.csv\";
            StudentMarks dataset1 = new StudentMarks(importFile);

            //Display in Textbox
            textBox1.Text = "";
            textBox1.Text += "Total Courses: " + dataset1.CalculateTotalCourses() + Environment.NewLine;
            textBox1.Text += "Total Hours Spent Studying: " + dataset1.CalculateTotalHoursStudying() + Environment.NewLine;
            textBox1.Text += "Average Study Time / Course: " + dataset1.AverageStudyTimePerCourse() + Environment.NewLine;
            textBox1.Text += "Total Marks:" + dataset1.CalculateTotalMarks() + Environment.NewLine;
            textBox1.Text += "Marks per Hour: " + dataset1.marksPerHour();


            string exportFile = "..\\..\\Student_MarksExport.csv";

            //Generate headings
            string headings = "";
            headings += "Total Courses, Totals Hours, Average, Total Marks, Marks/H\n";

            //Generate Data
            string data = "";
            data += dataset1.CalculateTotalCourses() + ",";
            data += dataset1.CalculateTotalHoursStudying() + ",";
            data += dataset1.AverageStudyTimePerCourse() + ",";
            data += dataset1.CalculateTotalMarks() + ",";
            data += dataset1.marksPerHour();

            //Export
            File.WriteAllText(exportFile, headings);
            File.AppendAllText(exportFile, data);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    }
}
