using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class Payment
    {
        [Key]
        public int payment_id { get; set; }

        public int booking_id { get; set; }

        public decimal amount { get; set; }

        public string method { get; set; }
    }
}