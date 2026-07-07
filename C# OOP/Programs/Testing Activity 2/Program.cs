using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Week12Practice
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
    public class StudentMarks
    {
        public List<int> noCourses = new List<int>();
        public List<double> studyTime = new List<double>();
        public List<double> marks = new List<double>();

        //Constructor
        public StudentMarks()
        {
            //Import File
            string importFile = "C:\\Users\\Alexa\\OneDrive\\Desktop\\Tafe Cert 4 IT\\Semester 1 2025\\Tuesday Object Oriented Programming\\Programs\\Testing Activity 2";

            //Open File
            string[] readFile = File.ReadAllLines(importFile);

            //Split and assign parts - Headings discarded
            for (int i = 1; i < readFile.Length; i++)
            {
                string[] parts = readFile[i].Split(',');
                noCourses.Add(Convert.ToInt32(parts[0]));
                studyTime.Add(Convert.ToDouble(parts[1]));
                marks.Add(Convert.ToDouble(parts[2]));
            }
        }

        public int calculateTotalCourses()
        {
            return noCourses.Count();
        }

        public double calculateTotalHoursStudying()
        {
            double studyHours = 0;
            for(int i = 0; i < studyTime.Count; i++)
            {
                studyHours += studyTime[i];
            }
            return studyHours;

        }

        public double averageStudyTimePerCourse()
        {
            List<double> study = new List<double>();
            for(int i = 0; i < noCourses.Count;i++)
            {
                
                study.Add(studyTime[i] / noCourses[i]);
            }

            return studyTime.Average();
        }
    }
}
