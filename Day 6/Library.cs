using System;
using System.Collections.Generic;
using System.Text;

namespace Day_6
{
    public class Library
    {
        private readonly List<LibraryItem> _items = new List<LibraryItem>();
        private readonly List<Member> _members = new List<Member>();
        public string addItem(LibraryItem item) 
        {
            _items.Add(item);
            return $"Item '{item.Title}' added to the library.";
        }
        public string AddMember(Member member) 
        {
            _members.Add(member);
            return $"Member : '{member.Name}' added to the library.";
        }
        public LibraryItem FindItemById(int id)  
        {
            LibraryItem? item = _items.Find(i => i.Id == id);

            if (item == null)
            {
                throw new Exception($"Item with ID {id} not found.");
            }
            return item;
        }
        public Member FindMemberByName(string name) 
        {
            Member? item = _members.Find(i => i.Name == name);

            if (item == null)
            {
                throw new Exception($"Member with name '{name}' not found.");
            }
            return item;
        }

        public void BorrowBook(int itemId, string memberName) 
        {
            Member member = FindMemberByName(memberName);
            LibraryItem item = FindItemById(itemId);

            if (!_items.Exists(i => i.Id == itemId))
            {
                throw new Exception($"Item with ID {itemId} not found");
            }
            if (member.BorrowedItems.Count >= Member.MaxBorrowLimit)
            {
                throw new InvalidOperationException($"Member '{memberName}' limit is out");
            }
            member.BorrowedItems.Add(item);
            item.Status = BookStatus.Borrowed;
        }
        public void ReturnBook(int itemId, string memberName)
        {
            LibraryItem item = FindItemById(itemId);
            Member member = FindMemberByName(memberName);

            if (!member.BorrowedItems.Contains(item))
                throw new InvalidOperationException($"Member '{memberName}' has not borrowed '{item.Title}'.");

            item.Status = BookStatus.Available;
            member.BorrowedItems.Remove(item);
        }

        public void PrintAll()
        {
            foreach (LibraryItem item in _items)
            {
                Console.WriteLine(item.GetInfo());
            }
        }
    }
}
