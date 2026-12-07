using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5.Animals
{
    public class Animal
    {
        public string? Name { get; set; }


        public Animal(string name)
        {
            Name = name;
        }

        public void Eat() 
        {
            Console.WriteLine($"{Name} is eating");
        }

        public virtual void MakeSound() 
        {
            Console.WriteLine($"{Name} is making a sound");
        }
    }

}