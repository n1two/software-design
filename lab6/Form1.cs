using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab6
{
    /// <summary>
    /// Lab 6 – Task 3 Student Challenge
    ///   Challenge 1: Asynchronous Update Operation
    ///   Challenge 2: Asynchronous Delete Operation
    ///   Challenge 3: ProgressBar with IProgress&lt;T&gt;
    ///   Challenge 4: Asynchronous Search by Title
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly BookstoreContext _context = new BookstoreContext();

        public Form1()
        {
            InitializeComponent();
            if (!DesignMode)
                _context.Database.EnsureCreated();
        }

        // ── Helpers ──────────────────────────────────────────────

        /// <summary>
        /// STUDENT CHALLENGE 3: IProgress&lt;int&gt; wired to prgProgress.
        /// Progress<T> marshals the report back to the UI thread automatically.
        /// </summary>
        private IProgress<int> MakeProgress() =>
            new Progress<int>(v => prgProgress.Value = Math.Clamp(v, 0, 100));

        private async Task LoadDataAsync(List<Book> filteredBooks = null,
                                         IProgress<int> progress = null)
        {
            try
            {
                progress?.Report(20);
                var books = filteredBooks
                            ?? await _context.Books.Include(b => b.Author).ToListAsync();
                progress?.Report(65);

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

                progress?.Report(100);
                await Task.Delay(400);   // let user see 100%
                prgProgress.Value = 0;
            }
            catch (Exception ex)
            {
                prgProgress.Value = 0;
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<Author> GetOrCreateAuthorAsync(string name)
        {
            var author = await _context.Authors
                             .FirstOrDefaultAsync(a => a.Name == name);
            if (author == null)
            {
                author = new Author { Name = name };
                _context.Authors.Add(author);
            }
            return author;
        }

        private void ClearFields()
        {
            txtBookID.Clear();
            txtBookTitle.Clear();
            txtAuthorName.Clear();
            txtSearch.Clear();
            txtBookTitle.Focus();
        }

        // ── Fetch (with IProgress) ────────────────────────────────

        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            btnFetchBooks.Enabled = false;
            try   { await LoadDataAsync(null, MakeProgress()); }
            finally { btnFetchBooks.Enabled = true; }
        }

        // ── Add ───────────────────────────────────────────────────

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Please fill in Book Title and Author Name.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnAddBook.Enabled        = false;
            prgProgress.Style         = ProgressBarStyle.Marquee;
            try
            {
                var author = await GetOrCreateAuthorAsync(txtAuthorName.Text);
                _context.Books.Add(new Book { Title = txtBookTitle.Text, Author = author });
                await _context.SaveChangesAsync();

                prgProgress.Style = ProgressBarStyle.Blocks;
                await LoadDataAsync(null, MakeProgress());
                ClearFields();
            }
            catch (Exception ex)
            {
                prgProgress.Style = ProgressBarStyle.Blocks;
                MessageBox.Show($"Error adding book:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnAddBook.Enabled = true; }
        }

        // ── STUDENT CHALLENGE 1: Asynchronous Update ─────────────

        private async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Select a book to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnUpdateBook.Enabled     = false;
            prgProgress.Style         = ProgressBarStyle.Marquee;
            try
            {
                var book = await _context.Books.Include(b => b.Author)
                               .FirstOrDefaultAsync(b => b.BookID == id);
                if (book != null)
                {
                    book.Title  = txtBookTitle.Text;
                    book.Author = await GetOrCreateAuthorAsync(txtAuthorName.Text);
                    await _context.SaveChangesAsync();

                    prgProgress.Style = ProgressBarStyle.Blocks;
                    await LoadDataAsync(null, MakeProgress());
                    MessageBox.Show("Book updated!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                prgProgress.Style = ProgressBarStyle.Blocks;
                MessageBox.Show($"Error updating:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnUpdateBook.Enabled = true; }
        }

        // ── STUDENT CHALLENGE 2: Asynchronous Delete ─────────────

        private async void btnDeleteBook_Click(object sender, EventArgs e)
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

            btnDeleteBook.Enabled     = false;
            prgProgress.Style         = ProgressBarStyle.Marquee;
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();

                    prgProgress.Style = ProgressBarStyle.Blocks;
                    await LoadDataAsync(null, MakeProgress());
                    ClearFields();
                    MessageBox.Show("Book deleted!", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                prgProgress.Style = ProgressBarStyle.Blocks;
                MessageBox.Show($"Error deleting:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnDeleteBook.Enabled = true; }
        }

        // ── STUDENT CHALLENGE 4: Asynchronous Search by Title ────

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearch.Enabled         = false;
            prgProgress.Style         = ProgressBarStyle.Marquee;
            try
            {
                var keyword = txtSearch.Text.Trim();
                var results = await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(keyword))
                    .ToListAsync();

                prgProgress.Style = ProgressBarStyle.Blocks;
                await LoadDataAsync(results, MakeProgress());
            }
            catch (Exception ex)
            {
                prgProgress.Style = ProgressBarStyle.Blocks;
                MessageBox.Show($"Search failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnSearch.Enabled = true; }
        }

        // ── UI Events ─────────────────────────────────────────────

        private void listBoxBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedItem is not null)
            {
                dynamic sel        = listBoxBooks.SelectedItem;
                txtBookID.Text     = sel.ID.ToString();
                txtBookTitle.Text  = sel.Title;
                txtAuthorName.Text = sel.AuthorName;
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
    }
}
