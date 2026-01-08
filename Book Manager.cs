using LibraryManagement.DAL;
using LibraryManagement.Models;
using System.Collections.Generic;
using System;

namespace LibraryManagement.BLL
{
    public class BookManager
    {
        private BookRepository _bookRepo = new BookRepository();

        public List<Book> GetAllBooks() => _bookRepo.GetAllBooks();

        public void AddNewBook(string title, string author, string isbn)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new Exception("Title is required!");
            _bookRepo.AddBook(new Book { Title = title, Author = author, ISBN = isbn });
        }

        public void UpdateBook(int id, string title, string author, string isbn)
        {
            if (id <= 0) throw new Exception("Please select a book first.");
            _bookRepo.UpdateBook(new Book { ID = id, Title = title, Author = author, ISBN = isbn });
        }

        public void DeleteBook(int id) => _bookRepo.DeleteBook(id);

        public List<Book> SearchBooks(string searchTerm) => _bookRepo.SearchBooks(searchTerm);

        // Updated status method
        public void UpdateBorrowedStatus(int bookId, bool isBorrowed)
        {
            if (bookId > 0) _bookRepo.UpdateIsBorrowed(bookId, isBorrowed);
        }
    }
}
