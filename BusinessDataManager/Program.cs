using System.Linq;


namespace HomeWork16_03_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Firm> firms = new List<Firm>
            {
                new Firm("Tech Solutions", new DateTime(2010, 5, 15), "Software Development", "Alice Johnson", 150, "123 Main St"),
                new Firm("Green Energy", new DateTime(2015, 3, 10), "Renewable Energy", "Bob Smith", 80, "456 Elm St"),
                new Firm("HealthCare Inc.", new DateTime(2005, 8, 20), "Healthcare Services", "Carol Davis", 200, "789 Oak St"),
                new Firm("EduTech", new DateTime(2018, 1, 5), "Educational Technology", "David Wilson", 50, "321 Pine St"),
                new Firm("Foodies", new DateTime(2012, 11, 30), "Food Delivery", "Eve Brown", 120, "654 Maple St")
            };

            var sortedFirms = firms.OrderBy(f => f.EmployeesCount).ToList();

            Console.WriteLine("--- Sorted by employeers count ---");
            foreach (var firm in sortedFirms)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");
            }

            var result = firms.Where(f => f.EmployeesCount > 100).ToList();
            var result2 = firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300).ToList();

            Console.WriteLine("--- Firms with more than 100 employees ---");
            foreach (var firm in result)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");
            }

            Console.WriteLine("--- Firms with 100 to 300 employees ---");
            foreach (var firm in result2)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");

            }
            var foodFirms = firms.Where(f => f.Name.Contains("Food"));

            Console.WriteLine("--- Firms with (Food) in the name ---");

            foreach (var firm in foodFirms)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");
            }

            var top3Firms = firms.OrderByDescending(f => f.EmployeesCount).Take(3);
            var antiTop2Firms = firms.OrderBy(f => f.EmployeesCount).Take(2);

            Console.WriteLine("--- Top 3 firms with the most employees ---");
            foreach (var firm in top3Firms)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");
            }

            Console.WriteLine("--- Top 2 firms with the least employees ---");
            foreach (var firm in antiTop2Firms)
            {
                Console.WriteLine($"Name: {firm.Name}, Employees: {firm.EmployeesCount}");
            }

            Console.WriteLine("--- Task 3: Employees ---");

            firms[0].Employees.Add(new Employee("John Doe", "Manager", "123-456-789", "john.doe@gmail.com", 5000));
            firms[0].Employees.Add(new Employee("Mary Smith", "Developer", "987-654-321", "mary.smith@gmail.com", 4000));

            firms[1].Employees.Add(new Employee("Anna White", "Manager", "321-654-987", "anna.white@gmail.com", 4500));
            firms[1].Employees.Add(new Employee("Tom Green", "Engineer", "555-321-111", "tom.green@google.com", 3800));

            firms[4].Employees.Add(new Employee("Eve Brown", "Manager", "111-222-333", "eve.brown@gmail.com", 4200));
            firms[4].Employees.Add(new Employee("Sam Food", "Cook", "444-555-666", "sam.food@google.com", 3000));

            Console.WriteLine("--- All employees in Tech Solutions ---");
            foreach (var emp in firms[0].Employees)
            {
                Console.WriteLine($"Name: {emp.Name}, Position: {emp.Position}, Salary: {emp.Salary}$");
            }

            Console.WriteLine("--- Employees with salary > 4000 ---");
            for (int i = 0; i < firms.Count; i++)
            {
                foreach (var emp in firms[i].Employees)
                {
                    if (emp.Salary > 4000)
                    {
                        Console.WriteLine($"Name: {emp.Name}, Position: {emp.Position}, Salary: {emp.Salary}$");
                    }
                }
            }

            Console.WriteLine("--- All Managers ---");
            for (int i = 0; i < firms.Count; i++)
            {
                foreach (var emp in firms[i].Employees)
                {
                    if (emp.Position == "Manager")
                    {
                        Console.WriteLine($"Name: {emp.Name}, Position: {emp.Position}, Salary: {emp.Salary}$");
                    }
                }
            }

            Console.WriteLine("--- Employees with '23' in phone ---");
            for (int i = 0; i < firms.Count; i++)
            {
                foreach (var emp in firms[i].Employees)
                {
                    if (emp.Phone.Contains("23"))
                    {
                        Console.WriteLine($"Name: {emp.Name}, Phone: {emp.Phone}");
                    }
                }
            }

            Console.WriteLine("--- Employees with Google email ---");
            for (int i = 0; i < firms.Count; i++)
            {
                foreach (var emp in firms[i].Employees)
                {
                    if (emp.Email.Contains("google.com"))
                    {
                        Console.WriteLine($"Name: {emp.Name}, Email: {emp.Email}");
                    }
                }
            }

            int[] numbers = { 121, 75, 81, 32, 56, 214 };

            int SumOfDigits(int n)
            {
                int sum = 0;
                while (n != 0)
                {
                    sum += n % 10;
                    n /= 10;
                }
                return sum;
            }

            var ascending = numbers.OrderBy(n => SumOfDigits(n)).ToArray();
            Console.WriteLine("--- Sorted ascending by sum of digits ---");
            foreach (var n in ascending)
            {
                Console.WriteLine($"Number: {n}, Sum of digits: {SumOfDigits(n)}");
            }

            var descending = numbers.OrderByDescending(n => SumOfDigits(n)).ToArray();
            Console.WriteLine("--- Sorted descending by sum of digits ---");
            foreach (var n in descending)
            {
                Console.WriteLine($"Number: {n}, Sum of digits: {SumOfDigits(n)}");
            }

            List<Laptop> laptops = new List<Laptop>
            {           
               new Laptop("XPS 13", "Dell", 3.1, 4, 1200, 2021),
               new Laptop("MacBook Pro", "Apple", 3.2, 8, 2500, 2022),
               new Laptop("ThinkPad X1", "Lenovo", 2.8, 4, 1500, 2020),
               new Laptop("Aspire 5", "Acer", 2.5, 4, 800, 2019),
               new Laptop("ROG Zephyrus", "Asus", 4.0, 8, 2000, 2023),
               new Laptop("MacBook Air", "Apple", 3.0, 4, 1800, 2022)
            };

            Console.WriteLine($"Total laptops: {laptops.Count}");

            Console.WriteLine("Laptops with price > 1500:");
            foreach (var laptop in laptops)
            {
                if (laptop.Price > 1500)
                    Console.WriteLine($"Model: {laptop.Model}, Price: {laptop.Price}$");
            }

            Console.WriteLine("Laptops with price between 1000 and 2000:");
            foreach (var laptop in laptops)
            {
                if (laptop.Price >= 1000 && laptop.Price <= 2000)
                    Console.WriteLine($"Model: {laptop.Model}, Price: {laptop.Price}$");
            }

            string brandToCheck = "Apple";
            Console.WriteLine($"Laptops by {brandToCheck}:");
            foreach (var laptop in laptops)
            {
                if (laptop.Brand == brandToCheck)
                    Console.WriteLine($"Model: {laptop.Model}, Price: {laptop.Price}$");
            }

            var minPriceLaptop = laptops.OrderBy(l => l.Price).First();
            var maxPriceLaptop = laptops.OrderByDescending(l => l.Price).First();
            Console.WriteLine($"Laptop with min price: {minPriceLaptop.Model}, Price: {minPriceLaptop.Price}$");
            Console.WriteLine($"Laptop with max price: {maxPriceLaptop.Model}, Price: {maxPriceLaptop.Price}$");

            var minCpuLaptop = laptops.OrderBy(l => l.CpuFrequency).First();
            Console.WriteLine($"Laptop with lowest CPU frequency: {minCpuLaptop.Model}, CPU: {minCpuLaptop.CpuFrequency} GHz");

            var newestLaptop = laptops.OrderByDescending(l => l.Year).First();
            Console.WriteLine($"Newest laptop: {newestLaptop.Model}, Year: {newestLaptop.Year}");

            var averagePrice = laptops.Average(l => l.Price);
            Console.WriteLine($"Average price: {averagePrice}$");

            Console.WriteLine("--- Laptops count by brand ---");
            var brands = laptops.Select(l => l.Brand).Distinct();
            foreach (var b in brands)
            {
                var count = laptops.Count(l => l.Brand == b);
                Console.WriteLine($"{b}: {count}");
            }

            Console.WriteLine("--- Laptops count by model ---");
            var models = laptops.Select(l => l.Model).Distinct();
            foreach (var m in models)
            {
                var count = laptops.Count(l => l.Model == m);
                Console.WriteLine($"{m}: {count}");
            }

            Console.WriteLine("--- Laptops count by year ---");
            var years = laptops.Select(l => l.Year).Distinct();
            foreach (var y in years)
            {
                var count = laptops.Count(l => l.Year == y);
                Console.WriteLine($"{y}: {count}");
            }
        }
    }
}
