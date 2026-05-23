using Microsoft.EntityFrameworkCore;
using ETicketBookingSystem.Models;

namespace ETicketBookingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> users { get; set; }

        public DbSet<Event> events { get; set; }

        public DbSet<Schedule> schedules { get; set; }

        public DbSet<Seat> seats { get; set; }

        public DbSet<Booking> bookings { get; set; }

        public DbSet<Payment> payments { get; set; }
    }
}