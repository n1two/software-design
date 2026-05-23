using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab7
{
    /// <summary>
    /// Lab 7 – Task 4 Student Challenge
    ///   Challenge 1: Asynchronous Search with Error Handling
    ///   Challenge 2: Asynchronous Data Import from a text file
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

        private async Task LoadDataAsync(List<Book> filteredBooks = null)
        {
            var books = filteredBooks
                        ?? await _context.Books.Include(b => b.Author).ToListAsync();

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

        private async Task<Author> GetOrCreateAuthorAsync(string name)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(a => a.Name == name);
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
            txtBookTitle.Focus();
        }

        // ── Standard CRUD (supporting controls) ──────────────────

        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            btnFetchBooks.Enabled = false;
            try   { await LoadDataAsync(); }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnFetchBooks.Enabled = true; }
        }

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Fill in Book Title and Author Name.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnAddBook.Enabled = false;
            try
            {
                var author = await GetOrCreateAuthorAsync(txtAuthorName.Text);
                _context.Books.Add(new Book { Title = txtBookTitle.Text, Author = author });
                await _context.SaveChangesAsync();
                await LoadDataAsync();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnAddBook.Enabled = true; }
        }

        private async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id)) return;
            btnUpdateBook.Enabled = false;
            try
            {
                var book = await _context.Books.Include(b => b.Author)
                               .FirstOrDefaultAsync(b => b.BookID == id);
                if (book != null)
                {
                    book.Title  = txtBookTitle.Text;
                    book.Author = await GetOrCreateAuthorAsync(txtAuthorName.Text);
                    await _context.SaveChangesAsync();
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnUpdateBook.Enabled = true; }
        }

        private async void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id)) return;
            if (MessageBox.Show($"Delete book ID {id}?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            btnDeleteBook.Enabled = false;
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();
                    await LoadDataAsync();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnDeleteBook.Enabled = true; }
        }

        // ── STUDENT CHALLENGE 1: Async Search with Error Handling ─

        /// <summary>
        /// Runs an async EF Core query filtered by title.
        /// Throws ArgumentException for empty input — caught by the caller.
        /// </summary>
        private async Task<List<Book>> SearchBooksAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Search keyword cannot be empty.");

            return await _context.Books
                .Include(b => b.Author)
                .Where(b => b.Title.Contains(keyword))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearch.Enabled  = false;
            prgSearch.Style    = ProgressBarStyle.Marquee;
            listBoxBooks.Items.Clear();

            try
            {
                // ► Await async search — UI stays responsive
                var books = await SearchBooksAsync(txtSearch.Text.Trim());
                prgSearch.Style = ProgressBarStyle.Blocks;
                await LoadDataAsync(books);
            }
            catch (ArgumentException argEx)
            {
                // Validation error: empty keyword
                prgSearch.Style = ProgressBarStyle.Blocks;
                MessageBox.Show(argEx.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Database / network failure
                prgSearch.Style = ProgressBarStyle.Blocks;
                MessageBox.Show($"Search failed:\n\n{ex.Message}", "Search Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Always restore UI — even if exception was thrown
                btnSearch.Enabled = true;
                prgSearch.Value   = 0;
            }
        }

        // ── STUDENT CHALLENGE 2: Async Data Import from File ─────

        /// <summary>
        /// Reads the file asynchronously line by line.
        /// Expected format: BookTitle|AuthorName
        /// </summary>
        private async Task ImportBooksFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found.", filePath);

            // ► Async file I/O — does not block UI thread
            var lines    = await File.ReadAllLinesAsync(filePath);
            int imported = 0, skipped = 0;

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    { skipped++; continue; }

                var parts = line.Split('|');
                if (parts.Length < 2)
                {
                    listBoxImport.Items.Add($"  ⚠  Bad format: {line}");
                    skipped++;
                    continue;
                }

                var title  = parts[0].Trim();
                var auth   = parts[1].Trim();

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(auth))
                    { listBoxImport.Items.Add($"  ⚠  Empty field: {line}"); skipped++; continue; }

                // Skip duplicates
                bool exists = await _context.Books
                    .AnyAsync(b => b.Title == title && b.Author.Name == auth);
                if (exists)
                    { listBoxImport.Items.Add($"  ⚙  Duplicate: {title}"); skipped++; continue; }

                var author = await GetOrCreateAuthorAsync(auth);
                _context.Books.Add(new Book { Title = title, Author = author });
                await _context.SaveChangesAsync();

                listBoxImport.Items.Add($"  ✔  Imported: {title}  –  {auth}");
                imported++;
            }

            listBoxImport.Items.Add("─────────────────────────────────────────");
            listBoxImport.Items.Add($"  Done — {imported} imported, {skipped} skipped.");
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title  = "Select Book Import File",
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
                txtImportPath.Text = dlg.FileName;
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImportPath.Text))
            {
                MessageBox.Show("Please select a file first.", "No File",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnImport.Enabled      = false;
            btnBrowse.Enabled      = false;
            listBoxImport.Items.Clear();
            lblImportStatus.Text   = "Importing…";

            try
            {
                await ImportBooksFromFileAsync(txtImportPath.Text);
                lblImportStatus.Text = "✔  Import completed!";
                await LoadDataAsync();   // refresh the main list
            }
            catch (FileNotFoundException fnfEx)
            {
                MessageBox.Show(fnfEx.Message, "File Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblImportStatus.Text = "Import failed – file not found.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import failed:\n{ex.Message}", "Import Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblImportStatus.Text = "Import failed.";
            }
            finally
            {
                btnImport.Enabled = true;
                btnBrowse.Enabled = true;
                if (listBoxImport.Items.Count > 0)
                    listBoxImport.TopIndex = listBoxImport.Items.Count - 1;
            }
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
