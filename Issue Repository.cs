using System;
using Microsoft.Data.SqlClient; // Using Microsoft.Data.SqlClient to match your other files

namespace LibraryManagement.DAL
{
    public class IssueRepository
    {
        public bool IssueBook(int bookId, int memberId, DateTime issueDate, DateTime dueDate)
        {
            // Use the central DbConnection class instead of a local string
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Insert into IssuedBooks
                    string queryIssue = @"INSERT INTO IssuedBooks (BookID, MemberID, IssueDate, DueDate, Status) 
                                         VALUES (@bid, @mid, @idate, @ddate, 'Issued')";

                    SqlCommand cmdIssue = new SqlCommand(queryIssue, conn, transaction);
                    cmdIssue.Parameters.AddWithValue("@bid", bookId);
                    cmdIssue.Parameters.AddWithValue("@mid", memberId);
                    cmdIssue.Parameters.AddWithValue("@idate", issueDate);
                    cmdIssue.Parameters.AddWithValue("@ddate", dueDate);
                    cmdIssue.ExecuteNonQuery();

                    // 2. Update the Books table status
                    // This is the specific command that turns the checkbox 'ON'
                    string queryUpdateBook = "UPDATE Books SET IsBorrowed = 1 WHERE ID = @bid";

                    SqlCommand cmdUpdate = new SqlCommand(queryUpdateBook, conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@bid", bookId);
                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}