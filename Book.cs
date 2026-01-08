namespace LibraryManagement.Models
{
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        // This MUST be bool for the checkbox to work automatically
        public bool IsBorrowed { get; set; }
    }
}