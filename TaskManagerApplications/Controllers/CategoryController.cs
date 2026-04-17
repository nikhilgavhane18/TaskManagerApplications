using Microsoft.AspNetCore.Mvc;
using TaskManagerApplications.Data;
using TaskManagerApplications.Models;

public class CategoryController : Controller
{
    private readonly ApplicationDbContext _context;
    public CategoryController(ApplicationDbContext context)
    {
        _context = context;
    }
        public IActionResult Index()
    {
        var Categories = _context.categories.ToList();
        return View(Categories);
    }
        
        public IActionResult Create(Category category)
    {
        if (ModelState.IsValid)
        {
            _context.categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        return View(category);
    }
          public IActionResult Edit(int id)
    {
        var category = _context.categories.Find(id);
        return View(category);
    }

    [HttpPost]
    public IActionResult Edit(Category category)
    {
        if (ModelState.IsValid)
        {
            _context.categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(category);
    }

    
    public IActionResult Delete(int id)
    {
        var category = _context.categories.Find(id);
        return View(category);
    }

   
    [HttpPost]
    public IActionResult Delete(Category category)
    {
        var data = _context.categories.Find(category.Id);
        _context.categories.Remove(data);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}


