using Microsoft.AspNetCore.Mvc;
using Application.Services;
using Domain.Entities;

namespace WebUI.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentService _service;

        public StudentController(StudentService svc)
        {
            _service = svc;
        }

        public IActionResult Index()
        {
            var students = _service.GetAll();
            return View(students);
        }

        [HttpPost]
        public IActionResult Save(Student student)
        {
            if (student.ID == 0)
                _service.Add(student);
            else
                _service.Update(student);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
