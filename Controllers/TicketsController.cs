using Collok1.Repositories;
using Collok1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Collok1.Controllers
{
    public class TicketsController : Controller
    {
        private TicketRepository repository;

        public TicketsController(TicketRepository repository)
        {
            this.repository = repository;
        }
        public IActionResult Index()
        {
            var tickets = repository.GetAll();
            return View(tickets);
        }

        public IActionResult ToggleCheckedIn(int id)
        {
            repository.ToggleCheckIn(id);
            return RedirectToAction("Index");
        }
        public IActionResult Sale(int? id)
        {
            if (id == null)
            {
                return View(new Ticket());
            }
            else
            {
                var ticket = repository.GetById(id.Value);
                if (ticket == null)
                {
                    return NotFound();
                }
                return View(ticket);
            }
        }
        public IActionResult Save(Ticket ticket)
        {
            if(!ModelState.IsValid)
            {
                return View("Sale",ticket);
            }
            if (ticket.Id==0)
            {
                repository.Add(ticket);
            }
            else
            {
                repository.Update(ticket);
            }

            return RedirectToAction("Index");
        }
    }
}
