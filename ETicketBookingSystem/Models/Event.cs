using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class Event
    {
        [Key]
        public int event_id { get; set; }

        public string title { get; set; }

        public string type { get; set; }

        public string venue { get; set; }

        public DateTime event_date { get; set; }
    }
}