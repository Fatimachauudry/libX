using LibraryManagement.DAL;

namespace LibraryManagement.BLL
{
    public class AuthManager
    {
        private readonly UserRepository _repo = new UserRepository();

        public bool Login(string user, string pass)
        {
            // Validation occurs ONLY in BL
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                return false;

            return _repo.ValidateUser(user, pass);
        }
    }
}