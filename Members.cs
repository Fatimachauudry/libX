using LibraryManagement.BLL;
using System;
using System.Windows.Forms;

namespace Library_Management
{
    public partial class MemberForm : Form
    {
        private MemberManager _memberManager = new MemberManager();
        private int selectedMemberId = 0;

        public MemberForm()
        {
            InitializeComponent();
        }

        // Standard Load Event
        private void MemberForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                dgvMembers.DataSource = _memberManager.GetMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a name.");
                    return;
                }

                _memberManager.AddNewMember(txtName.Text, txtEmail.Text, txtPhone.Text);
                MessageBox.Show("Member Added Successfully!");
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMemberId > 0)
                {
                    _memberManager.UpdateMember(selectedMemberId, txtName.Text, txtEmail.Text, txtPhone.Text);
                    MessageBox.Show("Member Updated!");
                    RefreshGrid();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Please select a member from the list first.");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMemberId > 0)
                {
                    var confirm = MessageBox.Show("Are you sure you want to delete this member?", "Confirm", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        _memberManager.DeleteMember(selectedMemberId);
                        MessageBox.Show("Member Deleted.");
                        RefreshGrid();
                        ClearInputs();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvMembers.DataSource = _memberManager.Search(txtSearch.Text);
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
                selectedMemberId = Convert.ToInt32(row.Cells["MemberID"].Value);
                txtName.Text = row.Cells["FullName"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString();
            }
        }

        // Helper method to reset the form
        private void ClearInputs()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            selectedMemberId = 0;
        }
    }
}