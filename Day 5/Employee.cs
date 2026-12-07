using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Day_5
{
    public class Employee
    {
        public string? Name { get; set; }
        public double Salary { get; set; }

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }
        public virtual void GetInfo() 
        {
            Console.WriteLine($"Name: {Name}, Salary: {Salary}");
        }
    }
}
