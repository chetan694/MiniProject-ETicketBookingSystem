using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;
using ETicketBookingSystem.DTOs;
namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> BookSeat(BookingDto data)
        {
            var seat = await _context.seats.FindAsync(data.seat_id);

            if (seat == null)
            {
                return BadRequest("Seat not found");
            }

            if (seat.status == "booked")
            {
                return BadRequest("Seat already booked");
            }

            seat.status = "booked";

            Booking booking = new Booking()
            {
                user_id = data.user_id,
                seat_id = data.seat_id,
                status = "confirmed",
                booked_at = DateTime.Now
            };

            _context.bookings.Add(booking);

            await _context.SaveChangesAsync();

            return Ok("Booking Confirmed");
        }
        [HttpGet("all")]
        public IActionResult GetAllBookings()
        {
            var data = from b in _context.bookings
                       join u in _context.users
                       on b.user_id equals u.user_id

                       join s in _context.seats
                       on b.seat_id equals s.seat_id

                       select new
                       {
                           BookingID = b.booking_id,
                           UserName = u.name,
                           Email = u.email,
                           SeatNo = s.seat_no,
                           BookingStatus = b.status,
                           BookingTime = b.booked_at
                       };

            return Ok(data.ToList());
        }
    }
}