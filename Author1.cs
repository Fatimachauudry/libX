using Microsoft.Data.SqlClient;
using LibraryManagement.DAL;

namespace LibraryManagement.DAL
{
    public class AuthorRepository
    {
        public int GetTotalAuthorsCount()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Authors";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
