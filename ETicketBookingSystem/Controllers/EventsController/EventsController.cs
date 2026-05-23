using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;

namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetEvents()
        {
            return Ok(_context.events.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddEvent(Event ev)
        {
            _context.events.Add(ev);

            await _context.SaveChangesAsync();

            return Ok(ev);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.events.FindAsync(id);

            if (ev == null)
            {
                return NotFound();
            }

            _context.events.Remove(ev);

            await _context.SaveChangesAsync();

            return Ok("Event Deleted");
        }
    }
}