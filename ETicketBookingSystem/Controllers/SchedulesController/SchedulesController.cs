using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;

namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SchedulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetSchedules()
        {
            return Ok(_context.schedules.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddSchedule(Schedule schedule)
        {
            _context.schedules.Add(schedule);

            await _context.SaveChangesAsync();

            return Ok(schedule);
        }
    }
}