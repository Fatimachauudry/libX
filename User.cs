namespace LibraryManagement.Models
{
    // The Parent Class
    public abstract class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }
}