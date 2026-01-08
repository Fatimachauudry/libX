using Microsoft.Data.SqlClient;

namespace LibraryManagement.DAL
{
    public static class DbConnection
    {
        // '.' works for default local instances. 
        // If using SQL Express, use '.\SQLEXPRESS'
        private static readonly string _connectionString =
            @"Server=.;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=30;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}