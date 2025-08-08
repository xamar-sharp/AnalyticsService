using Microsoft.AspNetCore.Mvc;

namespace AnalyticsService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(ILogger<AnalyticsController> logger)
        {
            _logger = logger;
        }

        [HttpGet("{value1}/{value2}")]
        public IActionResult Get(int value1,int value2)
        {
            return new ObjectResult(System.Text.Json.JsonSerializer.Serialize(new Models.AnalyticsModel() { Result = Convert.ToInt32(Math.Floor(Math.Pow((double)value1, (double)value2))) }));
        }
    }
}
