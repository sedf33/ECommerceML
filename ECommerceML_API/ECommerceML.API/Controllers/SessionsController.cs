
using ECommerceML.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceML.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SessionsController(AppDbContext context)
        {
            _context = context;
        }

        // Müşteri oturumlarını listeler
        [HttpGet]
        public async Task<IActionResult> GetAllSessions()
        {
            var sessions = await _context.OnlineShopperSessions
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .Take(100)
                .Select(s => new
                {
                    s.Id,
                    s.Month,
                    s.VisitorType,
                    s.ProductRelated,
                    s.PageValues,
                    s.Weekend,
                    s.Revenue
                })
                .ToListAsync();

            return Ok(sessions);
        }

        // ID'ye göre tek müşteri oturumu getirir
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSessionById(int id)
        {
            var session = await _context.OnlineShopperSessions
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new
                {
                    s.Id,
                    s.Administrative,
                    s.AdministrativeDuration,
                    s.Informational,
                    s.InformationalDuration,
                    s.ProductRelated,
                    s.ProductRelatedDuration,
                    s.BounceRates,
                    s.ExitRates,
                    s.PageValues,
                    s.SpecialDay,
                    s.Month,
                    s.OperatingSystems,
                    s.Browser,
                    s.Region,
                    s.TrafficType,
                    s.VisitorType,
                    s.Weekend,
                    s.Revenue
                })
                .FirstOrDefaultAsync();

            if (session == null)
                return NotFound("Müşteri oturumu bulunamadı.");

            return Ok(session);
        }
    }
}
