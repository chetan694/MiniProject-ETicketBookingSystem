using System.ComponentModel.DataAnnotations;

namespace ETicketBookingSystem.Models
{
    public class User
    {
        [Key]
        public int user_id { get; set; }

        public string name { get; set; }

        public string email { get; set; }

        public string password_hash { get; set; }

        public string phone { get; set; }
    }
}