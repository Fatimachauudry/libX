using Microsoft.Data.SqlClient;
using LibraryManagement.Models;
using System.Collections.Generic;
using System;

namespace LibraryManagement.DAL
{
    public class BookRepository
    {
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT ID, Title, Author, ISBN, IsBorrowed FROM Books";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            ID = (int)reader["ID"],
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            IsBorrowed = (bool)reader["IsBorrowed"]
                        });
                    }
                }
            }
            return books;
        }

        public void AddBook(Book book)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "INSERT INTO Books (Title, Author, ISBN, IsBorrowed) VALUES (@title, @author, @isbn, @isBorrowed)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", book.Title);
                cmd.Parameters.AddWithValue("@author", book.Author);
                cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                cmd.Parameters.AddWithValue("@isBorrowed", false);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBook(Book book)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "UPDATE Books SET Title=@title, Author=@author, ISBN=@isbn WHERE ID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", book.Title);
                cmd.Parameters.AddWithValue("@author", book.Author);
                cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                cmd.Parameters.AddWithValue("@id", book.ID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateIsBorrowed(int bookId, bool status)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "UPDATE Books SET IsBorrowed = @status WHERE ID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", bookId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // NEW METHOD: Fixes error in LibraryManager.cs
        public int GetTotalBooksCount()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Books";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public void DeleteBook(int bookId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "DELETE FROM Books WHERE ID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bookId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Book> SearchBooks(string keyword)
        {
            List<Book> books = new List<Book>();
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM Books WHERE Title LIKE @key OR Author LIKE @key";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            ID = (int)reader["ID"],
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            IsBorrowed = (bool)reader["IsBorrowed"]
                        });
                    }
                }
            }
            return books;
        }
    }
}