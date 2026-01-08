using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL
{
    public class UserRepository
    {
        public bool ValidateUser(string username, string password)
        {
            using (var conn = DbConnection.GetConnection())
            {
                // SQL code resides ONLY in DAL
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}