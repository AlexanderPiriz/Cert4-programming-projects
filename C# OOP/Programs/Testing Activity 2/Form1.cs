using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Week12Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            StudentMarks dataset1 = new StudentMarks();

            textBox1.Text = "";
            textBox1.Text += "Total Courses: " + dataset1.calculateTotalCourses() + Environment.NewLine;
            textBox1.Text += "Hours Studied: " + dataset1.calculateTotalHoursStudying() + Environment.NewLine;
            textBox1.Text += "Study Time / Course: + " + dataset1.averageStudyTimePerCourse() + Environment.NewLine;


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
