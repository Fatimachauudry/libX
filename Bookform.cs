using System;
using System.Collections.Generic;
using System.Drawing; // Required for Color
using System.Windows.Forms;
using LibraryManagement.BLL;
using LibraryManagement.Models;

namespace Library_Management
{
    public partial class Bookform : Form
    {
        private BookManager _bookManager = new BookManager();
        private int selectedBookId = 0;

        public Bookform()
        {
            InitializeComponent();

            // --- FIX FOR INSTANT CLICKING VIA CODE ---
            this.dgvBooks.EditMode = DataGridViewEditMode.EditOnEnter; //
            this.dgvBooks.ReadOnly = false;                           //
            this.dgvBooks.SelectionMode = DataGridViewSelectionMode.CellSelect; //
            // -----------------------------------------

            this.dgvBooks.CellClick += new DataGridViewCellEventHandler(this.dgvBooks_CellClick);
            this.dgvBooks.CellValueChanged += new DataGridViewCellEventHandler(this.dgvBooks_CellValueChanged); //
            this.dgvBooks.CurrentCellDirtyStateChanged += new EventHandler(this.dgvBooks_CurrentCellDirtyStateChanged); //
        }

        private void Bookform_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = _bookManager.GetAllBooks(); //

                if (dgvBooks.Columns.Contains("IsBorrowed"))
                {
                    dgvBooks.Columns["IsBorrowed"].HeaderText = "Borrowed Status";
                    dgvBooks.Columns["IsBorrowed"].ReadOnly = false; //
                }

                // Lock other columns and apply colors based on status
                foreach (DataGridViewRow row in dgvBooks.Rows)
                {
                    ApplyRowColor(row);
                }

                foreach (DataGridViewColumn col in dgvBooks.Columns)
                {
                    if (col.Name != "IsBorrowed") col.ReadOnly = true; //
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // Helper method to change row color based on Borrowed Status
        private void ApplyRowColor(DataGridViewRow row)
        {
            if (row.Cells["IsBorrowed"].Value != null && (bool)row.Cells["IsBorrowed"].Value == true)
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
                row.DefaultCellStyle.ForeColor = Color.White;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void dgvBooks_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBooks.IsCurrentCellDirty)
            {
                dgvBooks.CommitEdit(DataGridViewDataErrorContexts.Commit); //
            }
        }

        private void dgvBooks_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBooks.Columns[e.ColumnIndex].Name == "IsBorrowed")
            {
                bool isChecked = (bool)dgvBooks.Rows[e.RowIndex].Cells[e.ColumnIndex].Value; //
                int bookId = (int)dgvBooks.Rows[e.RowIndex].Cells["ID"].Value; //

                _bookManager.UpdateBorrowedStatus(bookId, isChecked); //

                // Update the color immediately when clicked
                ApplyRowColor(dgvBooks.Rows[e.RowIndex]);
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
                selectedBookId = (int)row.Cells["ID"].Value; //
                txtTitle.Text = row.Cells["Title"].Value?.ToString(); //
                txtAuthor.Text = row.Cells["Author"].Value?.ToString(); //
                txtISBN.Text = row.Cells["ISBN"].Value?.ToString(); //
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = ((TextBox)sender).Text;
                dgvBooks.DataSource = _bookManager.SearchBooks(keyword); //

                // Re-apply colors after search
                foreach (DataGridViewRow row in dgvBooks.Rows) ApplyRowColor(row);
            }
            catch (Exception) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _bookManager.AddNewBook(txtTitle.Text, txtAuthor.Text, txtISBN.Text); //
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId > 0)
            {
                _bookManager.UpdateBook(selectedBookId, txtTitle.Text, txtAuthor.Text, txtISBN.Text); //
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId > 0)
            {
                _bookManager.DeleteBook(selectedBookId); //
                LoadData();
            }
        }
    }
}
