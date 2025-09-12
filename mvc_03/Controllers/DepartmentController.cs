using Microsoft.AspNetCore.Mvc;
using mvc_03.BusinessLogic.Services;
using mvc_03.DataAccess.Models;

namespace mvc_03.WebApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _service;
        public DepartmentController(IDepartmentService service) => _service = service;

        public IActionResult Index() => View(_service.GetAll());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Department dept)
        {
            if (!ModelState.IsValid) return View(dept);
            _service.Create(dept);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var d = _service.GetById(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost]
        public IActionResult Edit(Department dept)
        {
            if (!ModelState.IsValid) return View(dept);
            _service.Edit(dept);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            _service.Remove(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
