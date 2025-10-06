using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC_EntityFramework_A18.Context;
using MVC_EntityFramework_A18.Models;

namespace MVC_EntityFramework_A18.Controllers
{
    public class ClientController : Controller
    {
        public ClientDataBaseContext _context;

        public ClientController(ClientDataBaseContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.clients.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.clients.Add(client);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(client);
        }

        public IActionResult Edit(int id)
        {
            var updatedClient = _context.clients.Find(id);
            if(updatedClient == null)
            {
                return NotFound();
            }
            return View(updatedClient);
        }

        [HttpPost]
        public IActionResult Edit(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.clients.Update(client);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(client);
        } 

        public IActionResult Delete(int id)
        {
            var deletedClient = _context.clients.Find(id); 
            if(deletedClient == null)
            {
                return NotFound();
            }
            _context.clients.Remove(deletedClient);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var detailOfClient = _context.clients.Find(id);
            if(detailOfClient == null)
            {
                return NotFound();
            }
            return View(detailOfClient);
        }
    }
}
