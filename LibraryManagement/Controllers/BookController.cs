using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class BookController : Controller
    {
        private readonly InMemoryRepository _repo;
        public BookController(InMemoryRepository repo) { _repo = repo; }

        public IActionResult Index(string search, string sort)
        {
            var books = _repo.Books.AsQueryable();


            if (!string.IsNullOrWhiteSpace(search))
            {
                books = books.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
            }


            if (sort == "newest")
                books = books.OrderByDescending(b => b.PublishedYear);
            else
                books = books.OrderBy(b => b.Title);


            ViewBag.Search = search;
            ViewBag.Sort = sort;
            return View(books.ToList());
        }


        public IActionResult Create() => View(new Book());


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!_repo.IsISBNUnique(model.ISBN))
            {
                ModelState.AddModelError("ISBN", "ISBN must be unique");
                return View(model);
            }

            _repo.AddBook(model);
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Details(int id)
        {
            var book = _repo.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }
    }
}
