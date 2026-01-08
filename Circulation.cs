using Microsoft.Data.SqlClient;
using LibraryManagement.DAL;

namespace LibraryManagement.DAL
{
    public class CirculationRepository
    {
        public int GetIssuedBooksCount()
        {
            using (var conn = DbConnection.GetConnection())
            {
                // Counts books where status is 'Issued'
                string query = "SELECT COUNT(*) FROM Circulation WHERE Status = 'Issued'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
