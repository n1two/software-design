using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab5
{
    /// <summary>
    /// Lab 5 – Task 7 Student Challenge
    ///   Challenge 1: Delete a Book by BookID
    ///   Challenge 2: Search Books by Author Name
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly BookstoreContext _context = new BookstoreContext();

        public Form1()
        {
            InitializeComponent();
            // Guard: Designer also runs the constructor — skip DB at design time
            if (!DesignMode)
                _context.Database.EnsureCreated();
        }

        // ── Helpers ──────────────────────────────────────────────

        private void LoadData(List<Book> filteredBooks = null)
        {
            var books = filteredBooks
                        ?? _context.Books.Include(b => b.Author).ToList();

            var display = books.Select(b => new
            {
                ID          = b.BookID,
                DisplayText = $"[{b.BookID,4}]  {b.Title,-35}  –  {b.Author?.Name ?? "Unknown"}",
                Title       = b.Title,
                AuthorName  = b.Author?.Name ?? ""
            }).ToList();

            listBoxBooks.DataSource    = null;
            listBoxBooks.DataSource    = display;
            listBoxBooks.DisplayMember = "DisplayText";
            listBoxBooks.ValueMember   = "ID";
        }

        private void ClearFields()
        {
            txtBookID.Clear();
            txtBookTitle.Clear();
            txtAuthorName.Clear();
            txtSearch.Clear();
            txtBookTitle.Focus();
        }

        // ── Standard CRUD ─────────────────────────────────────────

        private void btnFetchBooks_Click(object sender, EventArgs e) => LoadData();

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Please fill in Book Title and Author Name.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var author = _context.Authors.FirstOrDefault(a => a.Name == txtAuthorName.Text)
                             ?? new Author { Name = txtAuthorName.Text };
                _context.Books.Add(new Book { Title = txtBookTitle.Text, Author = author });
                _context.SaveChanges();
                LoadData();
                ClearFields();
                MessageBox.Show("Book added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Select a book first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var book = _context.Books.Include(b => b.Author)
                               .FirstOrDefault(b => b.BookID == id);
                if (book != null)
                {
                    book.Title  = txtBookTitle.Text;
                    book.Author = _context.Authors.FirstOrDefault(a => a.Name == txtAuthorName.Text)
                                  ?? new Author { Name = txtAuthorName.Text };
                    _context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Book updated!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── STUDENT CHALLENGE 1: Delete a Book by BookID ─────────

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Select a book to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Delete book ID {id}?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var book = _context.Books.Find(id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Book deleted!", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Book not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── STUDENT CHALLENGE 2: Search Books by Author Name ─────

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var keyword = txtSearch.Text.Trim();
                var results = _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Author.Name.Contains(keyword))
                    .ToList();
                LoadData(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── UI Events ─────────────────────────────────────────────

        private void listBoxBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedItem is not null)
            {
                dynamic sel     = listBoxBooks.SelectedItem;
                txtBookID.Text  = sel.ID.ToString();
                txtBookTitle.Text   = sel.Title;
                txtAuthorName.Text  = sel.AuthorName;
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
    }
}
