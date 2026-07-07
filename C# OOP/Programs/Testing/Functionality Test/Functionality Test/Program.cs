using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;

public class PaySlip
{
    public int WeekNumber { get; set; }
    public string EmployeeName { get; set; }
    public float WeekHours { get; set; }
    public float GrossPay { get; set; }
    public float Tax { get; set; }
    public float Super { get; set; }
    public float NetPay { get; set; }
}

class Program
{
    static void Main()
    {
        var paySlips = new List<PaySlip>
        {
            new PaySlip { WeekNumber = 25, EmployeeName = "Alice Smith", WeekHours = 38, GrossPay = 1520, Tax = 250, Super = 144, NetPay = 1126 },
            new PaySlip { WeekNumber = 25, EmployeeName = "Bob Lee", WeekHours = 40, GrossPay = 1600, Tax = 280, Super = 152, NetPay = 1168 }
        };

        using var writer = new StreamWriter("PaySlipOutput.csv");
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csv.WriteRecords(paySlips);

        Console.WriteLine("CSV export complete.");
    }
}