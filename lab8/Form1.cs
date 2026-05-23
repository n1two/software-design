using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient;

        // Pagination state
        private string _currentAuthor = "";
        private int _currentPageIndex = 0;
        private const int MaxResultsPerPage = 10;
        private int _totalItems = 0;

        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        private async void btnFetchBook_Click(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text.Trim();
            if (string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("Please enter an ISBN.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnFetchBook.Enabled = false;
            txtBookDetails.Text = "Fetching data...";

            try
            {
                string url = $"https://www.googleapis.com/books/v1/volumes?q=isbn:{isbn}";
                
                // Fetch from API
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<GoogleBooksResponse>(jsonResponse);

                if (result != null && result.TotalItems > 0 && result.Items != null && result.Items.Count > 0)
                {
                    var bookInfo = result.Items[0].VolumeInfo;
                    
                    string details = $"Title: {bookInfo?.Title ?? "N/A"}\r\n\r\n" +
                                     $"Author(s): {(bookInfo?.Authors != null ? string.Join(", ", bookInfo.Authors) : "N/A")}\r\n\r\n" +
                                     $"Publisher: {bookInfo?.Publisher ?? "N/A"}\r\n\r\n" +
                                     $"Published Date: {bookInfo?.PublishedDate ?? "N/A"}\r\n\r\n" +
                                     $"Page Count: {bookInfo?.PageCount?.ToString() ?? "N/A"}\r\n\r\n" +
                                     $"Description:\r\n{bookInfo?.Description ?? "No description available."}";
                    
                    txtBookDetails.Text = details;
                }
                else
                {
                    txtBookDetails.Text = "No book found with the provided ISBN.";
                }
            }
            catch (HttpRequestException httpEx)
            {
                txtBookDetails.Text = "Network Error.";
                MessageBox.Show($"Failed to connect to Google Books API:\n{httpEx.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                txtBookDetails.Text = "Request Timed Out.";
                MessageBox.Show("The API request timed out. Please check your internet connection.", "Timeout Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                txtBookDetails.Text = "An error occurred.";
                MessageBox.Show($"An unexpected error occurred:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnFetchBook.Enabled = true;
            }
        }

        private async void btnSearchAuthor_Click(object sender, EventArgs e)
        {
            string author = txtAuthor.Text.Trim();
            if (string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Please enter an author name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentAuthor = author;
            _currentPageIndex = 0;
            
            await LoadAuthorBooksAsync();
        }

        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPageIndex > 0)
            {
                _currentPageIndex--;
                await LoadAuthorBooksAsync();
            }
        }

        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            int maxPages = (int)Math.Ceiling((double)_totalItems / MaxResultsPerPage);
            if (_currentPageIndex < maxPages - 1)
            {
                _currentPageIndex++;
                await LoadAuthorBooksAsync();
            }
        }

        private async Task LoadAuthorBooksAsync()
        {
            btnSearchAuthor.Enabled = false;
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            listBoxBooks.Items.Clear();
            listBoxBooks.Items.Add("Searching...");
            lblPageInfo.Text = "Loading...";

            try
            {
                int startIndex = _currentPageIndex * MaxResultsPerPage;
                string url = $"https://www.googleapis.com/books/v1/volumes?q=inauthor:{Uri.EscapeDataString(_currentAuthor)}&startIndex={startIndex}&maxResults={MaxResultsPerPage}";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<GoogleBooksResponse>(jsonResponse);

                listBoxBooks.Items.Clear();

                if (result != null && result.TotalItems > 0 && result.Items != null)
                {
                    _totalItems = result.TotalItems;

                    foreach (var item in result.Items)
                    {
                        string title = item.VolumeInfo?.Title ?? "Unknown Title";
                        string pubDate = item.VolumeInfo?.PublishedDate ?? "Unknown Date";
                        listBoxBooks.Items.Add($"• {title} ({pubDate})");
                    }
                }
                else
                {
                    _totalItems = 0;
                    listBoxBooks.Items.Add("No books found for this author.");
                }
                
                UpdatePaginationUI();
            }
            catch (HttpRequestException httpEx)
            {
                listBoxBooks.Items.Clear();
                listBoxBooks.Items.Add("Network Error.");
                MessageBox.Show($"Failed to connect to Google Books API:\n{httpEx.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblPageInfo.Text = "Error";
            }
            catch (TaskCanceledException)
            {
                listBoxBooks.Items.Clear();
                listBoxBooks.Items.Add("Request Timed Out.");
                MessageBox.Show("The API request timed out.", "Timeout Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblPageInfo.Text = "Error";
            }
            catch (Exception ex)
            {
                listBoxBooks.Items.Clear();
                listBoxBooks.Items.Add("An unexpected error occurred.");
                MessageBox.Show($"An unexpected error occurred:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblPageInfo.Text = "Error";
            }
            finally
            {
                btnSearchAuthor.Enabled = true;
            }
        }

        private void UpdatePaginationUI()
        {
            if (_totalItems == 0)
            {
                lblPageInfo.Text = "Page 1 of 1 (0 items)";
                btnPrevPage.Enabled = false;
                btnNextPage.Enabled = false;
                return;
            }

            int totalPages = (int)Math.Ceiling((double)_totalItems / MaxResultsPerPage);
            int currentPageDisplay = _currentPageIndex + 1;
            
            lblPageInfo.Text = $"Page {currentPageDisplay} of {totalPages} ({_totalItems} items)";
            
            btnPrevPage.Enabled = _currentPageIndex > 0;
            btnNextPage.Enabled = _currentPageIndex < (totalPages - 1);
        }
    }
}
