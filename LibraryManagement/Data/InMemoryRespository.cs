using LibraryManagement.Models;


namespace LibraryManagement.Data
{
    public class InMemoryRepository
    {
        public List<Book> Books { get; set; } = new();
        public List<Member> Members { get; set; } = new();
        public List<Borrowing> Borrowings { get; set; } = new();


        private int _bookNextId = 1;
        private int _memberNextId = 1;
        private int _borrowingNextId = 1;


        public InMemoryRepository()
        {
            SeedData();
        }


        private void SeedData()
        {
            // 10 Books
            var books = new List<Book>
           {
new Book { Id = _bookNextId++, Title = "Clean Code", Author = "Robert C. Martin", ISBN = "ISBN-001", PublishedYear = 2008, AvailableCopies = 3 },
new Book { Id = _bookNextId++, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "ISBN-002", PublishedYear = 1999, AvailableCopies = 2 },
new Book { Id = _bookNextId++, Title = "Design Patterns", Author = "Erich Gamma", ISBN = "ISBN-003", PublishedYear = 1994, AvailableCopies = 1 },
new Book { Id = _bookNextId++, Title = "Refactoring", Author = "Martin Fowler", ISBN = "ISBN-004", PublishedYear = 1999, AvailableCopies = 4 },
new Book { Id = _bookNextId++, Title = "C# in Depth", Author = "Jon Skeet", ISBN = "ISBN-005", PublishedYear = 2019, AvailableCopies = 5 },
new Book { Id = _bookNextId++, Title = "Introduction to Algorithms", Author = "Cormen", ISBN = "ISBN-006", PublishedYear = 2009, AvailableCopies = 2 },
new Book { Id = _bookNextId++, Title = "Patterns of Enterprise Application Architecture", Author = "Martin Fowler", ISBN = "ISBN-007", PublishedYear = 2002, AvailableCopies = 1 },
new Book { Id = _bookNextId++, Title = "Head First Design Patterns", Author = "Eric Freeman", ISBN = "ISBN-008", PublishedYear = 2004, AvailableCopies = 2 },
new Book { Id = _bookNextId++, Title = "Pro ASP.NET Core", Author = "Adam Freeman", ISBN = "ISBN-009", PublishedYear = 2021, AvailableCopies = 3 },
new Book { Id = _bookNextId++, Title = "Domain-Driven Design", Author = "Eric Evans", ISBN = "ISBN-010", PublishedYear = 2003, AvailableCopies = 2 }
};


            Books.AddRange(books);


            // 8 Members
            var members = new List<Member>
{
new Member { Id = _memberNextId++, Name = "Alice", Email = "alice@example.com", MemberId = "M001" },
new Member { Id = _memberNextId++, Name = "Bob", Email = "bob@example.com", MemberId = "M002" },
new Member { Id = _memberNextId++, Name = "Charlie", Email = "charlie@example.com", MemberId = "M003" },
new Member { Id = _memberNextId++, Name = "Diana", Email = "diana@example.com", MemberId = "M004" },
new Member { Id = _memberNextId++, Name = "Eve", Email = "eve@example.com", MemberId = "M005" },
new Member { Id = _memberNextId++, Name = "Frank", Email = "frank@example.com", MemberId = "M006" },
new Member { Id = _memberNextId++, Name = "Grace", Email = "grace@example.com", MemberId = "M007" },
new Member { Id = _memberNextId++, Name = "Heidi", Email = "heidi@example.com", MemberId = "M008" }
};


            Members.AddRange(members);


            Borrowings.Add(new Borrowing { Id = _borrowingNextId++, MemberId = "M001", BookId = 1, BorrowDate = DateTime.UtcNow.AddDays(-5), ReturnDate = null });
            var b = Books.FirstOrDefault(x => x.Id == 1);
            if (b != null) b.AvailableCopies = Math.Max(0, b.AvailableCopies - 1);
        }


        public bool IsISBNUnique(string isbn) => !Books.Any(b => b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));
        public bool IsEmailUnique(string email) => !Members.Any(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        public bool IsMemberIdUnique(string memberId) => !Members.Any(m => m.MemberId.Equals(memberId, StringComparison.OrdinalIgnoreCase));

        public Book AddBook(Book book)
        {
            book.Id = _bookNextId++;
            Books.Add(book);
            return book;
        }

        public Member AddMember(Member member)
        {
            member.Id = _memberNextId++;
            Members.Add(member);
            return member;
        }

        public Borrowing AddBorrowing(Borrowing borrowing)
        {
            borrowing.Id = _borrowingNextId++;
            Borrowings.Add(borrowing);
            return borrowing;
        }
    }
}