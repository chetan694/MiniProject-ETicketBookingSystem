using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class Booking
    {
        [Key]
        public int booking_id { get; set; }

        public int user_id { get; set; }

        public int seat_id { get; set; }

        public string status { get; set; }

        public DateTime booked_at { get; set; }
    }
}