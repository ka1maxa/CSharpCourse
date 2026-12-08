using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public class BookNotAvailableException : Exception
    {
        public BookNotAvailableException(string message) : base(message)
        {
            throw new BookNotAvailableException("This book is not available for borrowing.");
        }
        
    }
}
