using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ProcessBooks(Book[] books)
        {
            List<string> results = new List<string>();
            foreach (Book book in books)
            {
                results.Add(book.GetInfo());
            }
            listBoxResults.DataSource = results;
        }

        private void btnShowInfo_Click_1(object sender, EventArgs e)
        {
            try
            {
                Book[] books =
                {
                    new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 15.99 },
                    new Magazine { Title = "National Geographic", Author = "Various", Price = 5.50, IssueNumber = 202 },
                    new Ebook { Title = "Clean Code", Author = "Robert C. Martin", Price = 25.00, FileSize = 4.2 },
                    new Textbook { Title = "University Physics", Author = "Young & Freedman", Price = 120.00, Subject = "Physics" },
                    new AudioBook { Title = "Becoming", Author = "Michelle Obama", Price = 19.95, Duration = 19.0, Narrator = "Michelle Obama" }
                };

                ProcessBooks(books);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


