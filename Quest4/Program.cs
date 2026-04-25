using System;
using System.Collections.Generic;

public interface IPayable
{
    decimal CalculateSalary();
    string GetPayInfo();
}

abstract class Employee : IPayable
{
    private static int _counter = 0;

    private string _name;
    private int _id;

    public string Name => _name;
    public int Id => _id;

    public Employee(string name)
    {
        _name = name;
        _id = ++_counter;
    }
    
    public abstract decimal CalculateSalary();
    
    public virtual string GetInfo()
    {
        return $"{Name} (ID: {Id})";
    }
    
    public string GetPayInfo()
    {
        return $"{GetInfo()}: {CalculateSalary()} руб.";
    }
}

class FullTimeEmployee : Employee
{
    public decimal MonthlySalary;

    public FullTimeEmployee(string name, decimal monthlySalary)
        : base(name)
    {
        MonthlySalary = monthlySalary;
    }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }
}

class PartTimeEmployee : Employee
{
    public decimal HourlyRate;
    public int HoursWorked;

    public PartTimeEmployee(string name, decimal hourlyRate, int hoursWorked)
        : base(name)
    {
        if (hourlyRate < 0 || hoursWorked < 0)
            throw new ArgumentException("Ставка и часы не могут быть отрицательными");

        if (hoursWorked > 300)
            throw new ArgumentOutOfRangeException(nameof(hoursWorked), "Часы не могут быть больше 300 в месяц");

        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }
    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            List<IPayable> employees = new List<IPayable>
            {
                new FullTimeEmployee("Анна", 50000),
                new PartTimeEmployee("Олег", 500, 80),
                new FullTimeEmployee("Мария", 60000)
            };

            foreach (var emp in employees)
            {
                Console.WriteLine(emp.GetPayInfo());
            }
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("Ошибка диапазона: " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка аргумента: " + ex.Message);
        }
    }
}