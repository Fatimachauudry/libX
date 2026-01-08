using Library_Management.DAL;
using LibraryManagement.DAL;
using LibraryManagement.Models;
using System.Collections.Generic;
using System;

namespace LibraryManagement.BLL
{
    public class LibraryManager
    {
        // --- REPOSITORIES ---
        private readonly BookRepository _bookRepo = new BookRepository();
        private readonly MemberRepository _memberRepo = new MemberRepository();
        private readonly AuthorRepository _authRepo = new AuthorRepository();
        private readonly GenreRepository _genreRepo = new GenreRepository();
        private readonly CirculationRepository _circRepo = new CirculationRepository();
        private readonly IssueRepository _issueRepo = new IssueRepository();
        private readonly ReturnRepository _returnRepo = new ReturnRepository();

        // --- DASHBOARD METHODS ---
        public int GetBooksCount() => _bookRepo.GetTotalBooksCount();
        public int GetMembersCount() => _memberRepo.GetTotalMembersCount();
        public int GetAuthorsCount() => _authRepo.GetTotalAuthorsCount();
        public int GetGenresCount() => _genreRepo.GetTotalGenresCount();
        public int GetIssuedCount() => _circRepo.GetIssuedBooksCount();

        // --- BOOK MANAGEMENT METHODS ---

        // Retrieves the full list of books for the DataGridView
        public List<Book> GetAllBooks() => _bookRepo.GetAllBooks();

        // Used by txtSearch_TextChanged to filter books
        public List<Book> SearchBooks(string keyword) => _bookRepo.SearchBooks(keyword);

        // Used by btnAdd_Click
        public void AddNewBook(string title, string author, string isbn)
        {
            _bookRepo.AddBook(new Book { Title = title, Author = author, ISBN = isbn });
        }

        // Used by btnUpdate_Click
        public void UpdateBook(int id, string title, string author, string isbn)
        {
            _bookRepo.UpdateBook(new Book { ID = id, Title = title, Author = author, ISBN = isbn });
        }

        // Used by btnDelete_Click
        public void DeleteBook(int id)
        {
            _bookRepo.DeleteBook(id);
        }

        // --- ISSUE LOGIC ---
        // Changed from 'void' to 'bool' to fix the CS0029 error in your Issue_Book form
        public bool ProcessBookIssue(int bookId, int memberId, DateTime issueDate, DateTime dueDate)
        {
            return _issueRepo.IssueBook(bookId, memberId, issueDate, dueDate);
        }

        // --- RETURN & FINE LOGIC ---

        public decimal CalculateLateFine(int bookId, int memberId)
        {
            DateTime dueDate = _returnRepo.GetDueDate(bookId, memberId);
            DateTime today = DateTime.Today;

            if (today > dueDate)
            {
                int lateDays = (today - dueDate).Days;
                decimal fineRate = 2.00m; // Adjust your rate here
                return lateDays * fineRate;
            }

            return 0.00m;
        }

        public void ProcessBookReturn(int bookId, int memberId)
        {
            // This updates IssuedBooks (status/date) AND resets Books.IsBorrowed to 0
            _returnRepo.UpdateReturnStatus(bookId, memberId);
        }
    }
}