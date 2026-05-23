using System;

namespace lab3
{
    public class Book
    {
        private string _title;
        private string _author;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty");
                _title = value;
            }
        }

        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be empty");
                _author = value;
            }
        }

        public double Price { get; set; }

        public virtual string GetInfo()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        private int _issueNumber;
        public int IssueNumber
        {
            get => _issueNumber;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Issue number cannot be negative");
                _issueNumber = value;
            }
        }

        public override string GetInfo()
        {
            return $"{Title} - Issue {IssueNumber}";
        }
    }

    public class Ebook : Book
    {
        public double FileSize { get; set; }

        public override string GetInfo()
        {
            return $"{Title} (Ebook, {FileSize}MB)";
        }
    }

    public class Textbook : Book
    {
        private string _subject;
        public string Subject
        {
            get => _subject;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Subject cannot be empty");
                _subject = value;
            }
        }

        public override string GetInfo()
        {
            return $"{Title} ({Subject}) by {Author}";
        }
    }

    public class AudioBook : Book
    {
        public double Duration { get; set; }
        public string Narrator { get; set; }

        public override string GetInfo()
        {
            return $"{Title} narrated by {Narrator} ({Duration} hrs)";
        }
    }
}

