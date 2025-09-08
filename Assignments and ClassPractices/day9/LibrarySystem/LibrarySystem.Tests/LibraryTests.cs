using NUnit.Framework;
using LibrarySystem;

namespace LibrarySystem.Tests
{
    public class LibraryTests
    {
        private Library library;

        [SetUp]
        public void Setup()
        {
            library = new Library();
        }

        [Test]
        public void Test_AddBook()
        {
            var book = new Book("Book A", "Author A", "ISBN001");
            library.AddBook(book);

            Assert.Contains(book, library.Books);
        }

        [Test]
        public void Test_RegisterBorrower()
        {
            var borrower = new Borrower("Alice", "CARD001");
            library.RegisterBorrower(borrower);

            Assert.Contains(borrower, library.Borrowers);
        }

        [Test]
        public void Test_BorrowBook()
        {
            var book = new Book("Book B", "Author B", "ISBN002");
            var borrower = new Borrower("Bob", "CARD002");

            library.AddBook(book);
            library.RegisterBorrower(borrower);

            bool success = library.BorrowBook("ISBN002", "CARD002");

            Assert.IsTrue(success);
            Assert.IsTrue(book.IsBorrowed);
            Assert.Contains(book, borrower.BorrowedBooks);
        }

        [Test]
        public void Test_ReturnBook()
        {
            var book = new Book("Book C", "Author C", "ISBN003");
            var borrower = new Borrower("Charlie", "CARD003");

            library.AddBook(book);
            library.RegisterBorrower(borrower);
            library.BorrowBook("ISBN003", "CARD003");

            bool success = library.ReturnBook("ISBN003", "CARD003");

            Assert.IsTrue(success);
            Assert.IsFalse(book.IsBorrowed);
            Assert.IsFalse(borrower.BorrowedBooks.Contains(book));
        }

        [Test]
        public void Test_ViewBooksAndBorrowers()
        {
            var book = new Book("Book D", "Author D", "ISBN004");
            var borrower = new Borrower("David", "CARD004");

            library.AddBook(book);
            library.RegisterBorrower(borrower);
            library.BorrowBook("ISBN004", "CARD004");

            var bookList = library.ViewBooks();
            var borrowerList = library.ViewBorrowers();

            Assert.That(bookList[0], Does.Contain("Borrowed"));
            Assert.That(borrowerList[0], Does.Contain("David"));
            Assert.That(borrowerList[0], Does.Contain("Book D"));
        }
    }
}
