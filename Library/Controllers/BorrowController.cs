using Library.Models;
using Library.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IGenRepo<Borrow> _dp;
        public BorrowController(IGenRepo<Borrow> dp)
        {
            _dp = dp;
        }
        // GET: BookController
        public IActionResult Index()
        {
            var enitites = _dp.GetAll();
            return View(enitites);
        }

        // GET: BookController/Details/5
        public IActionResult Details(int id)
        {
            var entity = _dp.GetById(id);
            return View(entity);
        }

        // GET: BookController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Borrow entity)
        {
            _dp.Add(entity);
            return RedirectToAction("Index");
        }

        // GET: BookController/Edit/5
        public IActionResult Edit(int id)
        {
            var entity = _dp.GetById(id);
            return View(entity);
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Borrow entity)
        {
            _dp.Update(entity);
            return RedirectToAction("Index");
        }

        // GET: BookController/Delete/5
        public IActionResult Delete(int id)
        {
            _dp.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: BookController/Delete/5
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
