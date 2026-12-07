using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class Person
    {
        public string? Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return "Name: " + Name + ", Age: " + 20;
        }
    }
} 
