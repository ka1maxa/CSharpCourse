using Day_6;

Library library = new Library();

library.addItem(new Book("k. gamsaxurdia"," didsotati"));
library.addItem(new Magazine("ucha", 14));
library.addItem(new Book("shotkesa", "vefxistyaosani"));
library.addItem(new Book("ilo", "ylea-adaminai??!"));
library.AddMember(new Member("Nika"));

try
{
    library.BorrowBook(1, "Nika");
    library.BorrowBook(2, "Nika");
    library.BorrowBook(3, "Nika");
    library.BorrowBook(4, "Nika");     
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"error: {ex.Message}");
}

try
{
    library.BorrowBook(1, "Nika");     
}
catch (BookNotAvailableException ex)
{
    Console.WriteLine($"error: {ex.Message}");
}

try
{
    library.BorrowBook(99, "Nika");    
}
catch (ArgumentException ex)
{
    Console.WriteLine($"error: {ex.Message}");
}

library.ReturnBook(1, "Nika");
library.PrintAll();