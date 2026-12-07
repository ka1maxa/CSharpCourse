using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class Manager : Employee
    {
        public string? Name { get; set; }

        public string? Department { get; set; }

        public Manager(string name, double salary, string department) : base(name, salary) 
        {
            Name = name;
            Department = department;
        }
        public virtual void GetInfo()
        {
            Console.WriteLine($"Name: {Name}, Salary: {Salary}, Department: {Department}");
        }
    }
}
