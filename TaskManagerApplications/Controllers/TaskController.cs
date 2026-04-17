using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TaskManagerApplications.Data;
using TaskManagerApplications.Models;

namespace TaskManagerApplications.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var Tasks = _context.tasks.ToList();
            return View(Tasks);
        }

        public IActionResult Create(Tasks task)
        {
            if (ModelState.IsValid)
            {
                _context.tasks.Add(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Edit(int id)
        {
            var task = _context.tasks.Find(id);
            return View(task);
        }
        [HttpPost]
        public IActionResult Edit(Tasks task)
        {
            if (ModelState.IsValid)
            {
                _context.tasks.Update(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(task);
        }

        public IActionResult Delete(int id)
        {
            var Tasks = _context.tasks.Find(id);
            return View(Tasks);
        }

        [HttpPost]
        public IActionResult Delete(Tasks task)
        {
            var data = _context.tasks.Find(task.Id);
            _context.tasks.Remove(data);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}
