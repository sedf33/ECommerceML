
using Microsoft.AspNetCore.Mvc;

namespace ECommerceML.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModelController : ControllerBase
    {
        [HttpGet("metrics")]
        public IActionResult GetModelMetrics()
        {
            var metrics = new
            {
                ModelName = "RandomForest_v1",
                Accuracy = 0.8856,
                Precision = 0.6163,
                Recall = 0.6937,
                F1Score = 0.6527
            };

            return Ok(metrics);
        }
    }
}
