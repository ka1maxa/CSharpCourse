using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Day_5.Animals
{
    public class Cat : Animal
    {
        public Cat(string name) : base(name) { }

        public override void MakeSound() 
        {
            Console.WriteLine($"{Name} is meowing");
        }
    }
}
