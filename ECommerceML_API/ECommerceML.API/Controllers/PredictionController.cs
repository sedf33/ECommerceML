
using ECommerceML.API.Data;
using ECommerceML.API.Models;
using ECommerceML.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceML.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly PredictionService _predictionService;
        private readonly AppDbContext _context;

        public PredictionController(
            PredictionService predictionService,
            AppDbContext context)
        {
            _predictionService = predictionService;
            _context = context;
        }

        [HttpPost("predict/{sessionId}")]
        public async Task<IActionResult> Predict(int sessionId)
        {
            var session = await _context.OnlineShopperSessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return NotFound("Müşteri oturumu bulunamadı.");

            var request = new PredictionRequest
            {
                Administrative = session.Administrative,
                AdministrativeDuration = session.AdministrativeDuration,
                Informational = session.Informational,
                InformationalDuration = session.InformationalDuration,
                ProductRelated = session.ProductRelated,
                ProductRelatedDuration = session.ProductRelatedDuration,
                BounceRates = session.BounceRates,
                ExitRates = session.ExitRates,
                PageValues = session.PageValues,
                SpecialDay = session.SpecialDay,
                Month = session.Month,
                OperatingSystems = session.OperatingSystems,
                Browser = session.Browser,
                Region = session.Region,
                TrafficType = session.TrafficType,
                VisitorType = session.VisitorType,
                Weekend = session.Weekend
            };

            PredictionResponse? result;

            try
            {
                result = await _predictionService.PredictAsync(request);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, "Python tahmin servisine ulaşılamıyor.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, "Python tahmin servisi zaman aşımına uğradı.");
            }

            if (result == null)
                return StatusCode(502, "Tahmin servisinden yanıt alınamadı.");

            var prediction = new Prediction
            {
                SessionId = sessionId,
                PredictionResult = result.Prediction,
                Probability = result.PurchaseProbability,
                ModelName = "RandomForest_v1",
                CreatedAt = DateTime.UtcNow
            };

            _context.Predictions.Add(prediction);
            await _context.SaveChangesAsync();

            return Ok(result);
        }
    }
}
