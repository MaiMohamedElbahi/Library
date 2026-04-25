using Library.Models;
using Library.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class MemberController : Controller
    {
        private readonly IGenRepo<Member> _dp;
        public MemberController(IGenRepo<Member> dp)
        {
            _dp = dp;
        }
        // GET: MemberController
        public IActionResult Index()
        {
            var enitites = _dp.GetAll();
            return View(enitites);
        }

        // GET: MemberController/Details/5
        public IActionResult Details(int id)
        {
            var entity = _dp.GetById(id);
            return View(entity);
        }

        // GET: MemberController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member entity)
        {
            _dp.Add(entity);
            return RedirectToAction("Index");
        }

        // GET: MemberController/Edit/5
        public IActionResult Edit(int id)
        {
            var entity = _dp.GetById(id);
            return View(entity);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Member entity)
        {
            _dp.Update(entity);
            return RedirectToAction("Index");
        }

        // GET: MemberController/Delete/5
        public IActionResult Delete(int id)
        {
            _dp.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
