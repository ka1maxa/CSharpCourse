using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class Circle : AbstractClassShape
    {
        public double R { get; set; }

        public override double Area() => Math.PI * R * R;
    }
}
