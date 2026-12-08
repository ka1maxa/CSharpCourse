using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public class Member
    {
        public string Name { get; set; }
        public List<LibraryItem> BorrowedItems { get; private set; } = new List<LibraryItem>();

        public const int MaxBorrowLimit = 3;
        public Member(string name)
        {
            Name = name;
        }
    }
}
