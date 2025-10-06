using CRUD_VAlidation_A20.Context;
using CRUD_VAlidation_A20.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_VAlidation_A20.Controllers
{
    public class EmployeeController : Controller
    {
        public EmployeeContext _context;
        public EmployeeController(EmployeeContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.employees.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            var employee_to_be_edited = _context.employees.Find(id);
            if(employee_to_be_edited == null)
            {
                return NotFound();
            }
            return View(employee_to_be_edited);
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            var employee_to_be_deleted = _context.employees.Find(id);
            if(employee_to_be_deleted == null)
            {
                return NotFound();
            }
            _context.employees.Remove(employee_to_be_deleted);
            _context.SaveChanges();
            return RedirectToAction("Index"); 
        }

        public IActionResult Details(int id)
        {
            var employeeDetails = _context.employees.Find(id);
            if(employeeDetails == null)
            {
                return NotFound();
            }
            return View(employeeDetails);
        }
    }
}
