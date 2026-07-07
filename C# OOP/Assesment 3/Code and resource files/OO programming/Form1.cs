using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace OO_programming
{
    /// <summary>
    /// Main form for the Weekly Pay Calculator application.
    /// Handles employee selection, pay calculation, and CSV export.
    /// </summary>
    public partial class Form1 : Form
    {
        private List<Employee> employees;
        private PaySlip currentSlip;

        /// <summary>
        /// Initializes the form and loads employee data into the list box.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            employees = EmployeeRepository.LoadEmployees("employee.csv");

            listBox1.Items.Clear();
            foreach (var emp in employees)
            {
                listBox1.Items.Add($"{emp.EmployeeId} - {emp.FirstName} {emp.LastName}");
            }
        }

        /// <summary>
        /// Retrieves the employee currently selected in the list box.
        /// </summary>
        /// <returns>The selected Employee object, or null if none selected.</returns>
        private Employee GetSelectedEmployee()
        {
            if (listBox1.SelectedIndex == -1)
                return null;

            return employees[listBox1.SelectedIndex];
        }

        /// <summary>
        /// Handles the Calculate button click event.
        /// Performs gross, tax, super, and net pay calculations
        /// and displays the results in the summary textbox.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            var emp = GetSelectedEmployee();
            if (emp == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (!decimal.TryParse(textBox1.Text, out decimal hoursWorked))
            {
                MessageBox.Show("Invalid hours worked.");
                return;
            }

            PayCalculator calculator;

            if (emp.ClaimsThreshold)
            {
                calculator = new PayCalculatorWithThreshold(emp.HourlyRate);
            }
            else
            {
                calculator = new PayCalculatorNoThreshold(emp.HourlyRate);
            }

            decimal gross = calculator.CalculateGross(hoursWorked);
            decimal tax = calculator.CalculateTax(gross);
            decimal super = calculator.CalculateSuper(gross);
            decimal net = calculator.CalculateNet(gross, tax, super);

            currentSlip = new PaySlip
            {
                EmployeeId = emp.EmployeeId,
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                WeekHours = hoursWorked,
                PayGrossCalculated = gross,
                TaxCalculated = tax,
                SuperCalculated = super,
                PayNetCalculated = net,
                SubmittedBy = "System",
                SubmittedDate = DateTime.Now
            };

            textBox2.Text =
                $"Employee: {emp.FirstName} {emp.LastName}\r\n" +
                $"Hourly Rate: {emp.HourlyRate:C}\r\n" +
                $"Hours Worked: {hoursWorked}\r\n\r\n" +
                $"Gross Pay: {gross:C}\r\n" +
                $"Tax: {tax:C}\r\n" +
                $"Super: {super:C}\r\n" +
                $"Net Pay: {net:C}";

            button2.Visible = true;
        }

        /// <summary>
        /// Handles the Save button click event.
        /// Exports the current payslip to a CSV file.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentSlip == null)
            {
                MessageBox.Show("No payslip to save.");
                return;
            }

            string fullName = $"{currentSlip.FirstName}{currentSlip.LastName}";
            string fileName = $"Pay_{fullName}_{DateTime.Now:yyyyMMddHHmmss}.csv";

            using (var writer = new StreamWriter(fileName))
            {
                writer.WriteLine("EmployeeId,FullName,HoursWorked,HourlyRate,TaxThreshold,GrossPay,Tax,NetPay,Superannuation");
                writer.WriteLine(
                    $"{currentSlip.EmployeeId}," +
                    $"{currentSlip.FirstName} {currentSlip.LastName}," +
                    $"{currentSlip.WeekHours}," +
                    $"{employees[listBox1.SelectedIndex].HourlyRate}," +
                    $"{(employees[listBox1.SelectedIndex].ClaimsThreshold ? "Y" : "N")}," +
                    $"{currentSlip.PayGrossCalculated}," +
                    $"{currentSlip.TaxCalculated}," +
                    $"{currentSlip.PayNetCalculated}," +
                    $"{currentSlip.SuperCalculated}"
                );
            }

            MessageBox.Show($"Payslip saved as {fileName}");
        }
    }
}
