using Microsoft.AspNetCore.Mvc;
using ETicketBookingSystem.Data;
using ETicketBookingSystem.Models;
using ETicketBookingSystem.DTOs;
namespace ETicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_context.users.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var existingUser = _context.users
                .FirstOrDefault(x => x.email == user.email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }

            _context.users.Add(user);

            await _context.SaveChangesAsync();

            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto login)
        {
            var existingUser = _context.users.FirstOrDefault(x =>
                x.email == login.email &&
                x.password_hash == login.password_hash);

            if (existingUser == null)
            {
                return BadRequest("Invalid Credentials");
            }

            return Ok("Login Successful");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            _context.users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok("User Deleted Successfully");
        }
    }
}