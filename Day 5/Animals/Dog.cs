using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Day_5.Animals
{
    public class Dog : Animal
    {
        public Dog(string name) : base(name) 
        {
        }
        public void Bark()
        {
            Console.WriteLine($"{Name} is barking");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} is barking");
        }
    }
}
