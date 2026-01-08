using Microsoft.Data.SqlClient;
using LibraryManagement.DAL;

namespace LibraryManagement.DAL
{
    public class GenreRepository
    {
        public int GetTotalGenresCount()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Genres";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
