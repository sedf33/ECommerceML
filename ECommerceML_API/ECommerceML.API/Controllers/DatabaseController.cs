
using ECommerceML.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceML.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatabaseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            bool connected = await _context.Database.CanConnectAsync();

            if (connected)
                return Ok("PostgreSQL bağlantısı başarılı!");

            return StatusCode(500, "Veritabanına bağlanılamadı.");
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions()
        {
            var sessions = await _context.OnlineShopperSessions
                .AsNoTracking()
                .Take(10)
                .ToListAsync();

            return Ok(sessions);
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetSessionCount()
        {
            var count = await _context.OnlineShopperSessions.CountAsync();

            return Ok(new { TotalSessions = count });
        }
    }
}
