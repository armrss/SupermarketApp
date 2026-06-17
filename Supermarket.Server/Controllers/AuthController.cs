using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Supermarket.Server.Data;
using Supermarket.Shared.DTO;
using Supermarket.Shared.Models;

namespace Supermarket.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (existing != null)
                return BadRequest(new AuthResponse { Success = false, Message = "Пользователь уже существует" });

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var user = new User { Username = request.Username, PasswordHash = hash, Role = request.Role };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponse { Success = true, Message = "Регистрация успешна" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new AuthResponse { Success = false, Message = "Неверный логин или пароль" });

            return Ok(new AuthResponse
            {
                Success = true,
                Message = "Вход выполнен",
                Username = user.Username,
                Role = user.Role,
                
            });
        }
    }
}