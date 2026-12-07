using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5
{
    public class StringHelper
    {
        public static string ReverseString (string s) 
        {
            char[] arr = new char[s.Length];
            for(int i = 0; i < s.Length; i++) 
            {
                arr[i] = s[s.Length - 1 - i];
            }
            return new string(arr);
        }

        public static int CountVowels(string s) 
        {
            int count = 0;
            foreach(char c in s.ToLower())
            {
                if("aeiou".Contains(c))
                {
                    count++;
                }
            }
            return count;
        }
    }
}
