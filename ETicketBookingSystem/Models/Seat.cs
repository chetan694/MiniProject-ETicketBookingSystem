using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class Seat
    {
        [Key]
        public int seat_id { get; set; }

        public int schedule_id { get; set; }

        public string seat_no { get; set; }

        public string status { get; set; }
    }
}