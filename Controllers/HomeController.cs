using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimpleCRUDOperation.Models;
using SimpleCRUDOperation.Repository;

namespace SimpleCRUDOperation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Student> StudentRepository;
        private readonly IUnitOfWork UnitOfWork;

        public HomeController(IUnitOfWork unitOfWork, IRepository<Student> studentRepository)
        {
            UnitOfWork = unitOfWork;
            StudentRepository = studentRepository;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var studentList = await StudentRepository.GetAllAsync();
            return View(studentList);
        }

        // Create GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create POST
        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                await StudentRepository.AddAsync(student);
                await UnitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Student added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }


        // Edit GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            Student studentFromDb = StudentRepository.Get(u => u.StudentId == id);
            if (studentFromDb == null)
            {
                return NotFound();
            }
            return View(studentFromDb);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                StudentRepository.Update(student);
                await UnitOfWork.SaveAsync();
                TempData["SuccessMessage"] = "Student Updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // Delete GET
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = StudentRepository.Get(u => u.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // Delete POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = StudentRepository.Get(u => u.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }



            StudentRepository.Remove(student);
            await UnitOfWork.SaveAsync();
            TempData["SuccessMessage"] = "Student deleted successfully!";

            return RedirectToAction(nameof(Index));
        }


        // Error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
