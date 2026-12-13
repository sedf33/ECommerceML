
using ECommerceML.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceML.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionHistoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PredictionHistoryController(AppDbContext context)
        {
            _context = context;
        }

        // Sayfalı tahmin geçmişi
        [HttpGet]
        public async Task<IActionResult> GetAllPredictions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            if (page < 1)
                return BadRequest("Sayfa numarası 1 veya daha büyük olmalıdır.");

            if (pageSize < 1 || pageSize > 100)
                return BadRequest("Sayfa boyutu 1 ile 100 arasında olmalıdır.");

            var query = _context.Predictions
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id);

            var totalCount = await query.CountAsync();

            var predictions = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new
                {
                    p.Id,
                    p.SessionId,
                    p.PredictionResult,
                    p.Probability,
                    p.ModelName,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                predictions
            });
        }

        // Belirli bir oturumun tahmin geçmişi
        [HttpGet("session/{sessionId}")]
        public async Task<IActionResult> GetPredictionsBySession(int sessionId)
        {
            var predictions = await _context.Predictions
                .AsNoTracking()
                .Where(p => p.SessionId == sessionId)
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.SessionId,
                    p.PredictionResult,
                    p.Probability,
                    p.ModelName,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(predictions);
        }
    }
}
