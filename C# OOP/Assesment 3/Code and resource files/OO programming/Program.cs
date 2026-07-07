using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace OO_programming
{
    /// <summary>
    /// Entry point for the Weekly Pay Calculator WinForms application.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// Starts the WinForms application and loads the main form.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    /// <summary>
    /// Class to capture details associated with an employee's pay slip record.
    /// </summary>
    public class PaySlip
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public int WeekNumber { get; set; }
        public decimal WeekHours { get; set; }

        public string SubmittedBy { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public decimal PayGrossCalculated { get; set; }
        public decimal TaxCalculated { get; set; }
        public decimal SuperCalculated { get; set; }
        public decimal PayNetCalculated { get; set; }
    }

    /// <summary>
    /// Base class to hold all Pay calculation functions.
    /// Default class behaviour is tax calculated with tax threshold applied.
    /// </summary>
    public class PayCalculator
    {
        public decimal HourlyRate { get; set; }
        public decimal SuperRate { get; set; } = 0.10m; // 10% super

        protected List<TaxBracket> TaxBrackets { get; set; }

        /// <summary>
        /// Creates a new PayCalculator using the specified tax schedule and hourly rate.
        /// </summary>
        /// <param name="taxSchedulePath">CSV file containing tax bracket definitions.</param>
        /// <param name="hourlyRate">Hourly pay rate for the employee.</param>
        public PayCalculator(string taxSchedulePath, decimal hourlyRate)
        {
            HourlyRate = hourlyRate;
            TaxBrackets = TaxScheduleLoader.LoadFromCsv(taxSchedulePath);
        }

        /// <summary>
        /// Calculates gross pay based on hours worked and hourly rate.
        /// </summary>
        /// <param name="hoursWorked">Number of hours worked for the week.</param>
        /// <returns>Gross pay rounded to two decimal places.</returns>
        public virtual decimal CalculateGross(decimal hoursWorked)
        {
            return Math.Round(HourlyRate * hoursWorked, 2);
        }

        /// <summary>
        /// Calculates tax payable using the loaded tax bracket schedule.
        /// </summary>
        /// <param name="grossPay">Gross pay amount.</param>
        /// <returns>Tax payable rounded to two decimal places.</returns>
        public virtual decimal CalculateTax(decimal grossPay)
        {
            var bracket = TaxBrackets
                .First(b => grossPay >= b.LowerBound && grossPay < b.UpperBound);

            decimal x = Math.Floor(grossPay) + 0.99m;
            decimal tax = bracket.RateA * x - bracket.RateB;

            return Math.Round(tax, 2);
        }

        /// <summary>
        /// Calculates superannuation based on gross pay.
        /// </summary>
        /// <param name="grossPay">Gross pay amount.</param>
        /// <returns>Superannuation amount.</returns>
        public virtual decimal CalculateSuper(decimal grossPay)
        {
            return Math.Round(grossPay * SuperRate, 2);
        }

        /// <summary>
        /// Calculates net pay after tax and superannuation deductions.
        /// </summary>
        /// <param name="grossPay">Gross pay amount.</param>
        /// <param name="tax">Tax payable.</param>
        /// <param name="super">Superannuation amount.</param>
        /// <returns>Net pay rounded to two decimal places.</returns>
        public virtual decimal CalculateNet(decimal grossPay, decimal tax, decimal super)
        {
            return Math.Round(grossPay - tax - super, 2);
        }
    }

    /// <summary>
    /// Extends PayCalculator class handling No tax threshold.
    /// </summary>
    public class PayCalculatorNoThreshold : PayCalculator
    {
        /// <summary>
        /// Creates a calculator using the no-threshold tax schedule.
        /// </summary>
        /// <param name="hourlyRate">Employee hourly rate.</param>
        public PayCalculatorNoThreshold(decimal hourlyRate)
            : base("taxrate-nothreshold.csv", hourlyRate)
        {
        }
    }

    /// <summary>
    /// Extends PayCalculator class handling With tax threshold.
    /// </summary>
    public class PayCalculatorWithThreshold : PayCalculator
    {
        /// <summary>
        /// Creates a calculator using the threshold tax schedule.
        /// </summary>
        /// <param name="hourlyRate">Employee hourly rate.</param>
        public PayCalculatorWithThreshold(decimal hourlyRate)
            : base("taxrate-withthreshold.csv", hourlyRate)
        {
        }
    }

    /// <summary>
    /// Represents a single tax bracket row from a tax schedule.
    /// </summary>
    public class TaxBracket
    {
        public decimal LowerBound { get; set; }
        public decimal UpperBound { get; set; }
        public decimal RateA { get; set; }
        public decimal RateB { get; set; }
    }

    /// <summary>
    /// Loads tax schedules from CSV files.
    /// </summary>
    public static class TaxScheduleLoader
    {
        /// <summary>
        /// Reads a CSV file and converts each row into a TaxBracket object.
        /// </summary>
        /// <param name="path">Path to the tax schedule CSV file.</param>
        /// <returns>List of tax brackets.</returns>
        public static List<TaxBracket> LoadFromCsv(string path)
        {
            var brackets = new List<TaxBracket>();

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(',');
                if (parts.Length != 4) continue;

                brackets.Add(new TaxBracket
                {
                    LowerBound = decimal.Parse(parts[0]),
                    UpperBound = decimal.Parse(parts[1]),
                    RateA = decimal.Parse(parts[2]),
                    RateB = decimal.Parse(parts[3])
                });
            }

            return brackets;
        }
    }

    /// <summary>
    /// Represents an employee record loaded from employee.csv.
    /// </summary>
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal HourlyRate { get; set; }
        public bool ClaimsThreshold { get; set; }
    }

    /// <summary>
    /// Loads employee data from a CSV file into Employee objects.
    /// </summary>
    public static class EmployeeRepository
    {
        /// <summary>
        /// Reads employee.csv and converts each row into an Employee instance.
        /// </summary>
        /// <param name="path">Path to the employee CSV file.</param>
        /// <returns>List of employees.</returns>
        public static List<Employee> LoadEmployees(string path)
        {
            var list = new List<Employee>();

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(',');
                if (parts.Length != 5) continue;

                list.Add(new Employee
                {
                    EmployeeId = int.Parse(parts[0]),
                    FirstName = parts[1],
                    LastName = parts[2],
                    HourlyRate = decimal.Parse(parts[3]),
                    ClaimsThreshold = parts[4].Trim().ToUpper() == "Y"
                });
            }

            return list;
        }
    }
}
