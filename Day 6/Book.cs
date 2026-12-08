using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public class Book : LibraryItem
    {
        public Book(string author, string title) : base(title)
        {
            Author = author;
        }

        public string Author { get; set; }

        public override string GetInfo()
        {
            return $"ID: {Id}, Title: {Title}, Author: {Author}, Status: {Status}";     
        }
    }
}
