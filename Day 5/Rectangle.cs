using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class Rectangle : AbstractClassShape
    {
        public double W { get; set; }
        public double H { get; set; }

        public override double Area() => W * H;
    }
}
