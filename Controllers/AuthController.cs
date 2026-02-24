using Chucks_Kitchen.DTOs; // We will create this folder/file next
using Chucks_Kitchen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chucks_Kitchen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            // Edge Case: Check if email already exists
            var userExists = await _context.Users.AnyAsync(u => u.Email == request.Email);
            if (userExists)
            {
                return BadRequest("This email is already registered.");
            }

            // Create the new User object
            var newUser = new User
            {
                Email = request.Email,
                PhoneNumber = request.PhoneNumber ?? "",
                PasswordHash = request.Password, // For now, we use plain text. We will add hashing later!
                ReferralCode = request.ReferralCode,
                Role = "Customer",
                IsVerified = false,
                OtpCode = "123456" // Hardcoded for testing; in reality, this is random
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Registration successful!", Otp = newUser.OtpCode });
        }
    }
}