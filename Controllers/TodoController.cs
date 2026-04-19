using Microsoft.AspNetCore.Mvc;
using TodoGit.Data;
using TodoGit.Models;
using System.Linq;

namespace TodoGit.Controllers
{
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Todos.ToList());
        }

        [HttpPost]
        public IActionResult Create(string taskName)
        {
            if (!string.IsNullOrEmpty(taskName))
            {
                _context.Todos.Add(new Todo { TaskName = taskName });
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var todo = _context.Todos.Find(id);
            _context.Todos.Remove(todo);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}