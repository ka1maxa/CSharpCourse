using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public abstract class LibraryItem
    {
        public int Id { get; private set; }
        public string Title { get; set; }
        private static int _nextId = 1;

        public BookStatus Status { get; set; } = BookStatus.Available;
        public LibraryItem(string title)
        {
            Id = _nextId++;
            Title = title;
        }
        public abstract string GetInfo();
    }
}

