# LINQ and Collections - Task 02

**.NET Development (C#)**

## Project Description
This console application uses LINQ to answer questions about a list of employee objects. It demonstrates filtering, selecting, sorting, grouping, and aggregate calculations.

## LINQ Concepts Used
- `Where`: Finds employees whose salary is greater than Rs. 50,000.
- `Select`: Retrieves employee names.
- `OrderBy`: Sorts employees by salary in ascending order.
- `GroupBy`: Groups employees by department.
- Aggregate methods: `Count`, `Average`, and `Sum`.

## Project Files
- `Program.cs` - Contains sample employee data and LINQ queries.
- `Employee.cs` - Defines the Employee class and its properties.
- `LINQCollections.csproj` - .NET console project configuration.

## How to Run
Install the .NET 8 SDK, open this folder in Terminal, and run:

```bash
dotnet restore
dotnet build
dotnet run
```

## Sample Questions Answered
1. Which employees earn more than Rs. 50,000?
2. What are the names of all employees?
3. How are employees ordered by salary?
4. Which employees belong to each department?
5. What are the employee count, average salary, and total salary?

## Author
Abhishek Verma
