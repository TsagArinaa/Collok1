using Collok1.Models;
namespace Collok1.Repositories
{
    public class TicketRepository
    {
        private List<Ticket> tickets=new List<Ticket>();
        private int currentId = 1;

        public List<Ticket> GetAll()
        {
            return tickets;
        }

        public Ticket GetById(int id)
        {
            foreach (var ticket in tickets)
            {
                if (ticket.Id == id)
                {
                    return ticket;
                }
            }
            return null;
        }
        public void Add(Ticket ticket)
        {
            ticket.Id = currentId++;
            ticket.Data = DateTime.Now;
            tickets.Add(ticket);
        }
        public void Update(Ticket ticket)
        {
            var existing = GetById(ticket.Id);
            if (existing != null)
            {
                existing.FIO=ticket.FIO;
                existing.SeatNumber=ticket.SeatNumber;
                existing.Price=ticket.Price;
                existing.IsCheckedIn=ticket.IsCheckedIn;
            }
        }

        public void Delete(int  id)
        {
            var ticket = GetById(id);
            if (ticket != null)
            {
                tickets.Remove(ticket);
            }
            
        }

        public void ToggleCheckIn(int id)
        {
            var ticket=GetById(id);
            if (ticket != null)
            {
                ticket.IsCheckedIn=!ticket.IsCheckedIn;
            }
        }
    }
}
