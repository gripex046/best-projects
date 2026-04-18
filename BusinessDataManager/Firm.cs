using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace HomeWork16_03_2026
{
    internal class Firm
    {
        public string Name { get; set; }
        public DateTime FoundDate { get; set; }
        public string Business { get; set; }
        public string Director { get; set; }
        public int EmployeesCount { get; set; }
        public string Address { get; set; }

        public List<Employee> Employees { get; set; } = new List<Employee>();

        public Firm(string name, DateTime foundDate, string business, string director, int employeesCount, string address)
        {
            Name = name;
            FoundDate = foundDate;
            Business = business;
            Director = director;
            EmployeesCount = employeesCount;
            Address = address;
        }
    }   
}
