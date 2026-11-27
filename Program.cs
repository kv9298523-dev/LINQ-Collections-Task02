using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee("Aarav", "IT", 50000),
            new Employee("Priya", "HR", 42000),
            new Employee("Rahul", "IT", 60000),
            new Employee("Sneha", "Finance", 55000),
            new Employee("Neha", "HR", 45000),
            new Employee("Kabir", "Finance", 65000)
        };

        // 1. Where: Find employees with salary greater than Rs. 50,000
        var highSalaryEmployees = employees
            .Where(e => e.Salary > 50000)
            .Select(e => e.Name);

        Console.WriteLine("1. Employees earning more than Rs. 50,000:");
        Console.WriteLine(string.Join(", ", highSalaryEmployees));

        // 2. Select: Get only employee names
        var employeeNames = employees.Select(e => e.Name);

        Console.WriteLine("\n2. All employee names:");
        Console.WriteLine(string.Join(", ", employeeNames));

        // 3. OrderBy: Sort employees by salary
        var sortedEmployees = employees
            .OrderBy(e => e.Salary)
            .Select(e => $"{e.Name} - Rs. {e.Salary:N0}");

        Console.WriteLine("\n3. Employees sorted by salary (low to high):");
        Console.WriteLine(string.Join("\n", sortedEmployees));

        // 4. GroupBy: Group employees by department
        var departmentGroups = employees
            .GroupBy(e => e.Department)
            .Select(g => $"{g.Key}: {string.Join(", ", g.Select(e => e.Name))}");

        Console.WriteLine("\n4. Employees grouped by department:");
        Console.WriteLine(string.Join("\n", departmentGroups));

        // 5. Aggregate queries: Count, Average and Total
        int employeeCount = employees.Count();
        double averageSalary = employees.Average(e => e.Salary);
        double totalSalary = employees.Sum(e => e.Salary);

        Console.WriteLine("\n5. Salary and employee summary:");
        Console.WriteLine($"Total employees: {employeeCount}");
        Console.WriteLine($"Average salary: Rs. {averageSalary:N2}");
        Console.WriteLine($"Total salary: Rs. {totalSalary:N2}");
    }
}
