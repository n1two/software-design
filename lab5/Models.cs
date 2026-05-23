using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace lab5
{
    public class Author
    {
        [Key]
        public int AuthorID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public int AuthorID { get; set; }
        
        public virtual Author Author { get; set; }

        public override string ToString()
        {
            return $"[{BookID}] {Title} by {Author?.Name}";
        }
    }
}
