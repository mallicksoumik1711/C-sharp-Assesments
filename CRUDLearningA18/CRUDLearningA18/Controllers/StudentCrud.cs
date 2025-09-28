using CRUDLearningA18.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUDLearningA18.Controllers
{
    public class StudentCrud : Controller
    {
        static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Soumik", Age = 21 },
            new Student { Id = 2, Name = "Abhinav", Age = 31 },
            new Student { Id = 3, Name = "Shubhash", Age = 81 }
        };
        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            students.Add(student);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int Id)
        {
            var editedStudent = students.FirstOrDefault(i => i.Id == Id);
            if(editedStudent == null)
            {
                return NotFound();
            }
            return View(editedStudent);
        }

        [HttpPost]
        public IActionResult Edit(Student updatedStudent)
        {
            var uStudent = students.FirstOrDefault(i => i.Id == updatedStudent.Id);
            if(uStudent == null)
            {
                return NotFound();
            }
            uStudent.Name = updatedStudent.Name;
            uStudent.Age = updatedStudent.Age;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            var deletedStudent = students.FirstOrDefault(i => i.Id == Id);
            if(deletedStudent == null)
            {
                return NotFound();
            }
            students.Remove(deletedStudent);
            return RedirectToAction("Index");
        }
    }
}
