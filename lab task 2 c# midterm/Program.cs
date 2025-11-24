using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class Employee
{

    private string _name;
    private double _salary;


    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public double Salary
    {
        get { return _salary; }
        protected set { _salary = value; }
    }


    public Employee(string name, double salary)
    {
        _name = name;
        _salary = salary;
    }


    public virtual void Work()
    {
        Console.WriteLine($"{Name} is working on generic tasks.");
    }
}

public class Manager : Employee
{

    public Manager(string name, double salary) : base(name, salary) { }


    public override void Work()
    {
        Console.WriteLine($"{Name} is managing the team.");
    }
}

public class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }


    public Developer(string name, double salary, string programmingLanguage)
        : base(name, salary)
    {
        ProgrammingLanguage = programmingLanguage;
    }


    public override void Work()
    {
        Console.WriteLine($"{Name} is writing code in {ProgrammingLanguage}.");
    }
}

class Program
{
    static void Main(string[] args)
    {

        Employee[] employees =
                {
            new Manager("Alice", 90000),
            new Developer("Bob", 80000, "C#"),
            new Developer("Charlie", 82000, "C++")
        };

        Console.WriteLine("Employee Work Activities:\n");


        foreach (Employee emp in employees)
        {
            emp.Work();
        }

        Console.ReadLine();
    }
}
