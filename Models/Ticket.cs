namespace Collok1.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string SeatNumber { get; set; }
        public DateTime Data {  get; set; }= DateTime.Now;
        public decimal Price { get; set; }
        public bool IsCheckedIn { get; set; } = false;
    }
}
