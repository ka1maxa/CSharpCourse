using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine(string title, int issueNumber) : base(title) 
        {
            IssueNumber = issueNumber;
        }
        public override string GetInfo()
        {
            return $"ID: {Id}, Title: {Title}, Issue Number: {IssueNumber}, Status: {Status}";
        }
    }
}
