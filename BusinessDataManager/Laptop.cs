using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork16_03_2026
{
    internal class Laptop
    {
        public string Model { get; set; }
        public string Brand { get; set; }
        public double CpuFrequency { get; set; }
        public int Cores { get; set; }
        public decimal Price { get; set; }
        public int Year { get; set; }

        public Laptop(string model, string brand, double cpuFrequency, int cores, decimal price, int year)
        {
            Model = model;
            Brand = brand;
            CpuFrequency = cpuFrequency;
            Cores = cores;
            Price = price;
            Year = year;
        }
    }
}
