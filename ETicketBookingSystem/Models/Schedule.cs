using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class Schedule
    {
        [Key]
        public int schedule_id { get; set; }

        public int event_id { get; set; }

        public DateTime start_time { get; set; }

        public DateTime end_time { get; set; }
    }
}