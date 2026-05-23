using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;

namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetSeats()
        {
            return Ok(_context.seats.ToList());
        }

        [HttpGet("available")]
        public IActionResult GetAvailableSeats()
        {
            var seats = _context.seats
                .Where(x => x.status == "available")
                .ToList();

            return Ok(seats);
        }

        [HttpPost]
        public async Task<IActionResult> AddSeat(Seat seat)
        {
            _context.seats.Add(seat);

            await _context.SaveChangesAsync();

            return Ok(seat);
        }
    }
}