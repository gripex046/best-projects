using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork16_03_2026
{
    internal class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }

        public Employee(string name, string position, string phone, string email, decimal salary)
        {
            Name = name;
            Position = position;
            Phone = phone;
            Email = email;
            Salary = salary;
        }
    }
}
