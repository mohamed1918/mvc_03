using Microsoft.AspNetCore.Mvc;
using mvc_03.DataAccess.Data;
using mvc_03.DataAccess.Models;

public class DepartmentController : Controller
{
    private readonly ApplicationDbContext _context;
    public DepartmentController(ApplicationDbContext context) { _context = context; }

    public IActionResult Index() => View(_context.Departments.ToList());

    public IActionResult Create() => View();
    [HttpPost]
    public IActionResult Create(Department d) { _context.Add(d); _context.SaveChanges(); return RedirectToAction("Index"); }

    public IActionResult Edit(int id) => View(_context.Departments.Find(id));
    [HttpPost]
    public IActionResult Edit(Department d) { _context.Update(d); _context.SaveChanges(); return RedirectToAction("Index"); }

    public IActionResult Details(int id) => View(_context.Departments.Find(id));

    public IActionResult Delete(int id) => View(_context.Departments.Find(id));
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id) { var dep = _context.Departments.Find(id); _context.Remove(dep); _context.SaveChanges(); return RedirectToAction("Index"); }
}
