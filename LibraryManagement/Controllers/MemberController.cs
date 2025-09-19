using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class MemberController : Controller
    {
            private readonly InMemoryRepository _repo;
            public MemberController(InMemoryRepository repo) { _repo = repo; }


            public IActionResult Index()
            {
                return View(_repo.Members);
            }


            public IActionResult Create() => View(new Member());


            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(Member model)
            {
                if (!ModelState.IsValid) return View(model);


                if (!_repo.IsEmailUnique(model.Email))
                {
                    ModelState.AddModelError("Email", "Email must be unique");
                    return View(model);
                }


                if (string.IsNullOrWhiteSpace(model.MemberId))
                {
                    model.MemberId = $"M{_repo.Members.Count + 1:D3}";
                }
                else if (!_repo.IsMemberIdUnique(model.MemberId))
                {
                    ModelState.AddModelError("MemberId", "MemberId must be unique");
                    return View(model);
                }


                _repo.AddMember(model);
                return RedirectToAction(nameof(Index));
            }
        }
}
