using System;
using System.Windows.Forms;
using LibraryManagement.BLL;

namespace Library_Management.Models
{
    public partial class Issue_Book : Form
    {
        private readonly LibraryManager _manager = new LibraryManager();

        public Issue_Book()
        {
            InitializeComponent();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validate that fields are not empty
                if (string.IsNullOrWhiteSpace(txtBookID.Text) || string.IsNullOrWhiteSpace(txtMemberID.Text))
                {
                    MessageBox.Show("Please enter both Book ID and Member ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Parse inputs
                if (!int.TryParse(txtBookID.Text, out int bId) || !int.TryParse(txtMemberID.Text, out int mId))
                {
                    MessageBox.Show("IDs must be numeric numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Optional: Add a check here if your Manager has a 'IsBookAvailable' method
                // This prevents issuing a book that is already checked out.

                // 4. Process the issue via BLL
                bool success = _manager.ProcessBookIssue(bId, mId, dtpIssueDate.Value, dtpDueDate.Value);

                if (success)
                {
                    MessageBox.Show("Book Issued Successfully! The book status has been updated to 'Borrowed'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Could not issue book. Please check if the IDs are correct or if the book is already borrowed.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Issue_Book_Load(object sender, EventArgs e)
        {
            // Set default Due Date to 14 days from today
            dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
        }
    }
}