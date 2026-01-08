using System;
using System.Windows.Forms;
using LibraryManagement.BLL;

namespace Library_Management.Models
{
    public partial class Return_Book : Form
    {
        // Link to your updated Business Logic Layer
        private readonly LibraryManager _manager = new LibraryManager();

        public Return_Book()
        {
            InitializeComponent();
        }

        // Action: Check how much the user owes BEFORE returning
        private void btnCheckFine_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInputs())
                {
                    int bId = int.Parse(txtBookID.Text);
                    int mId = int.Parse(txtMemberID.Text);

                    decimal fine = _manager.CalculateLateFine(bId, mId);

                    if (fine > 0)
                    {
                        lblFineStatus.Text = $"FINE DUE: ${fine:N2}";
                        lblFineStatus.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblFineStatus.Text = "No fine. Book is on time.";
                        lblFineStatus.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not calculate fine: " + ex.Message);
            }
        }

        // Action: Finalize the Return in the Database
        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInputs())
                {
                    int bId = int.Parse(txtBookID.Text);
                    int mId = int.Parse(txtMemberID.Text);

                    // 1. Process the return (Updates IssuedBooks and resets Books.IsBorrowed)
                    _manager.ProcessBookReturn(bId, mId);

                    MessageBox.Show("Book Successfully Returned!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close(); // Close the form after success
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing return: " + ex.Message);
            }
        }

        // Simple validation to prevent empty inputs
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text) || string.IsNullOrWhiteSpace(txtMemberID.Text))
            {
                MessageBox.Show("Please enter both Book ID and Member ID.");
                return false;
            }
            return true;
        }
    }
}
