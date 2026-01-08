using System;
using System.Data.SqlClient;

namespace Library_Management.DAL
{
    public class ReturnRepository
    {
        // Change "YOUR_SERVER" to "." or your actual server name
        string connectionString = "Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True";

        public DateTime GetDueDate(int bookId, int memberId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Updated table name: IssuedBooks | Updated column name: ReturnDate
                string sql = "SELECT DueDate FROM IssuedBooks WHERE BookID = @BID AND MemberID = @MID AND ReturnDate IS NULL";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@BID", bookId);
                cmd.Parameters.AddWithValue("@MID", memberId);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return result != null ? Convert.ToDateTime(result) : DateTime.Now;
            }
        }

        public void UpdateReturnStatus(int bookId, int memberId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // We use a Transaction to ensure both tables update together
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Update IssuedBooks: Mark the return date and set status
                    string sqlUpdateIssue = "UPDATE IssuedBooks SET ReturnDate = @Today, Status = 'Returned' " +
                                            "WHERE BookID = @BID AND MemberID = @MID AND ReturnDate IS NULL";

                    SqlCommand cmd1 = new SqlCommand(sqlUpdateIssue, conn, transaction);
                    cmd1.Parameters.AddWithValue("@Today", DateTime.Now);
                    cmd1.Parameters.AddWithValue("@BID", bookId);
                    cmd1.Parameters.AddWithValue("@MID", memberId);
                    cmd1.ExecuteNonQuery();

                    // 2. Update Books: Set IsBorrowed back to 0 (False)
                    string sqlUpdateBook = "UPDATE Books SET IsBorrowed = 0 WHERE ID = @BID";

                    SqlCommand cmd2 = new SqlCommand(sqlUpdateBook, conn, transaction);
                    cmd2.Parameters.AddWithValue("@BID", bookId);
                    cmd2.ExecuteNonQuery();

                    transaction.Commit(); // Save both changes
                }
                catch (Exception)
                {
                    transaction.Rollback(); // If one fails, cancel both
                    throw;
                }
            }
        }
    }
}
