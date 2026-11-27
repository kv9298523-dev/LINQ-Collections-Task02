public class Employee
{
    public string Name { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }

    public Employee(string name, string department, double salary)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new System.ArgumentException("Employee name cannot be empty.");

        if (string.IsNullOrWhiteSpace(department))
            throw new System.ArgumentException("Department cannot be empty.");

        if (salary < 0)
            throw new System.ArgumentException("Salary cannot be negative.");

        Name = name;
        Department = department;
        Salary = salary;
    }
}
