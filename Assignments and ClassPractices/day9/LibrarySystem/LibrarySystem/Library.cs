using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public class Library
    {
        public List<Book> Books { get; }
        public List<Borrower> Borrowers { get; }

        public Library()
        {
            Books = new List<Book>();
            Borrowers = new List<Borrower>();
        }

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void RegisterBorrower(Borrower borrower)
        {
            Borrowers.Add(borrower);
        }

        public bool BorrowBook(string isbn, string libraryCardNumber)
        {
            var book = Books.FirstOrDefault(b => b.ISBN == isbn && !b.IsBorrowed);
            var borrower = Borrowers.FirstOrDefault(b => b.LibraryCardNumber == libraryCardNumber);

            if (book != null && borrower != null)
            {
                borrower.BorrowBook(book);
                return true;
            }
            return false;
        }

        public bool ReturnBook(string isbn, string libraryCardNumber)
        {
            var book = Books.FirstOrDefault(b => b.ISBN == isbn && b.IsBorrowed);
            var borrower = Borrowers.FirstOrDefault(b => b.LibraryCardNumber == libraryCardNumber);

            if (book != null && borrower != null && borrower.BorrowedBooks.Contains(book))
            {
                borrower.ReturnBook(book);
                return true;
            }
            return false;
        }

        public List<string> ViewBooks()
        {
            return Books.Select(b => $"{b.Title} by {b.Author} - {(b.IsBorrowed ? "Borrowed" : "Available")}").ToList();
        }

        public List<string> ViewBorrowers()
        {
            return Borrowers.Select(b =>
                $"{b.Name} (Card: {b.LibraryCardNumber}) - Borrowed: {string.Join(", ", b.BorrowedBooks.Select(book => book.Title))}"
            ).ToList();
        }
    }
}
