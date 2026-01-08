namespace LibraryManagement.Models
{
    // This is Inheritance! MemberModel inherits from User
    public class MemberModel : User
    {
        public int MemberID { get; set; }
        public string Email { get; set; }
        // FullName, Username, and Password are inherited from User!
    }
}