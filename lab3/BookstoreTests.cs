using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using lab3;

namespace lab3
{
    [TestFixture]
    public class PolymorphismTests
    {
        [Test]
        public void TestBookCreation()
        {
            Book book = new Book { Title = "C# Programming", Author = "John Smith" };
            ClassicAssert.AreEqual("C# Programming", book.Title);
            ClassicAssert.AreEqual("John Smith", book.Author);
        }

        [Test]
        public void TestMagazineCreation()
        {
            Magazine magazine = new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 };
            ClassicAssert.AreEqual("Tech Weekly", magazine.Title);
            ClassicAssert.AreEqual(12, magazine.IssueNumber);
        }

        [Test]
        public void TestPolymorphism_GetInfo_Method()
        {
            Book[] books = new Book[]
            {
                new Book { Title = "Generic Book", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 },
                new Ebook { Title = "Learn C#", Author = "Mark Jones", FileSize = 5 }
            };

            ClassicAssert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            ClassicAssert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            ClassicAssert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }

        [Test]
        public void TestInvalidMagazineCreation()
        {
            NUnit.Framework.Assert.Throws<ArgumentException>(() => new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 });
        }

        [Test]
        public void TestEmptyBookTitle()
        {
            NUnit.Framework.Assert.Throws<ArgumentException>(() => new Book { Title = "", Author = "John Smith" });
        }

        [Test]
        public void TestEmptyTextbookSubject()
        {
            NUnit.Framework.Assert.Throws<ArgumentException>(() => new Textbook { Title = "Math", Author = "Dr. Euler", Subject = "" });
        }
    }
}




