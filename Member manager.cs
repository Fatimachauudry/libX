using LibraryManagement.DAL;
using System.Data;
using System;

namespace LibraryManagement.BLL
{
    public class MemberManager
    {
        // Link to the Data Layer
        private MemberRepository _repo = new MemberRepository();

        // 1. Get all members for the grid
        public DataTable GetMembers() => _repo.GetAllMembers();

        // 2. Logic to add a member (with a simple check)
        public void AddNewMember(string name, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Member name cannot be empty!");

            _repo.AddMember(name, email, phone);
        }

        // 3. Logic to update a member
        public void UpdateMember(int id, string name, string email, string phone)
        {
            if (id <= 0) throw new Exception("Please select a member from the list.");
            _repo.UpdateMember(id, name, email, phone);
        }

        // 4. Logic to delete a member
        public void DeleteMember(int id)
        {
            _repo.DeleteMember(id);
        }

        // 5. Search logic
        public DataTable Search(string text) => _repo.SearchMembers(text);

        // 6. This will show the count on your Dashboard
        public int GetTotalMembersCount() => _repo.GetTotalMembersCount();
    }
}
