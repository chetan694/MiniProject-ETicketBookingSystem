using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;

namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetPayments()
        {
            return Ok(_context.payments.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> MakePayment(Payment payment)
        {
            _context.payments.Add(payment);

            await _context.SaveChangesAsync();

            return Ok(payment);
        }
    }
}