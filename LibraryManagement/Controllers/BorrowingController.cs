using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly InMemoryRepository _repo;
        public BorrowingController(InMemoryRepository repo) { _repo = repo; }
        public IActionResult Index()
        {
            var borrowings = _repo.Borrowings.Select(br => new
            {
                br.Id,
                Member = _repo.Members.FirstOrDefault(m => m.MemberId == br.MemberId)?.Name,
                br.MemberId,
                Book = _repo.Books.FirstOrDefault(b => b.Id == br.BookId)?.Title,
                ISBN = _repo.Books.FirstOrDefault(b => b.Id == br.BookId)?.ISBN,
                br.BorrowDate,
                br.ReturnDate
            }).ToList();

            return View(borrowings);
        }
        public IActionResult Create(Borrowing model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Members = _repo.Members;
                ViewBag.Books = _repo.Books;
                return View(model);
            }


            var member = _repo.Members.FirstOrDefault(m => m.MemberId == model.MemberId);
            if (member == null)
            {
                ModelState.AddModelError("MemberId", "Member not found");
                ViewBag.Members = _repo.Members;
                ViewBag.Books = _repo.Books;
                return View(model);
            }


            var book = _repo.Books.FirstOrDefault(b => b.Id == model.BookId);
            if (book == null)
            {
                ModelState.AddModelError("BookId", "Book not found");
                ViewBag.Members = _repo.Members;
                ViewBag.Books = _repo.Books;
                return View(model);
            }


            if (book.AvailableCopies <= 0)
            {
                ModelState.AddModelError("BookId", "No available copies to borrow");
                ViewBag.Members = _repo.Members;
                ViewBag.Books = _repo.Books;
                return View(model);
            }


            // Perform borrow
            book.AvailableCopies -= 1;
            model.BorrowDate = DateTime.UtcNow;
            model.ReturnDate = null;
            _repo.AddBorrowing(model);


            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(int id)
        {
            var br = _repo.Borrowings.FirstOrDefault(x => x.Id == id);
            if (br == null) return NotFound();


            if (br.ReturnDate != null) return BadRequest("Already returned");


            br.ReturnDate = DateTime.UtcNow;
            var book = _repo.Books.FirstOrDefault(b => b.Id == br.BookId);
            if (book != null) book.AvailableCopies += 1;


            return RedirectToAction(nameof(Index));
        }
    }
}
