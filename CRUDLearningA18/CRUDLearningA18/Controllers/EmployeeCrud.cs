using CRUDLearningA18.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Xml.Linq;

namespace CRUDLearningA18.Controllers
{
    public class EmployeeCrud : Controller
    {
        static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Abhinav", Description = "Employee 1", City = "Bangalore" },
            new Employee { Id = 2, Name = "Aditya", Description = "Employee 2", City = "Delhi" },
            new Employee { Id = 3, Name = "Rahul", Description = "Employee 3", City = "Pune" },
        };
        public IActionResult Index()
        {
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            employees.Add(employee);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int Id)
        {
            var editedEmployee = employees.FirstOrDefault(i => i.Id == Id);
            if(editedEmployee == null)
            {
                return NotFound();
            }
            return View(editedEmployee);
        }

        [HttpPost]

        public IActionResult Edit(Employee updatedEmployee)
        {
            var uEmployee = employees.FirstOrDefault(i=> i.Id == updatedEmployee.Id);
            if(uEmployee == null)
            {
                return NotFound();
            }
            uEmployee.Name = updatedEmployee.Name;
            uEmployee.Description = updatedEmployee.Description;
            uEmployee.City = updatedEmployee.City;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            var deletedEmployee = employees.FirstOrDefault(i => i.Id == Id);
            if (deletedEmployee == null)
            {
                return NotFound();
            }
            employees.Remove(deletedEmployee);
            return RedirectToAction("Index");
        }
    }
}
