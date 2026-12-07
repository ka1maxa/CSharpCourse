using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class Students
    {
        public static int Count = 0;
        public  Students() 
        {
            Count++;
        }
        public static void PrintCount()
        {
            Console.WriteLine($"Count: {Count}");
        }
    }
}
