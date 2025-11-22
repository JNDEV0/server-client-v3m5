using Microsoft.AspNetCore.Mvc;

namespace v3m5RedesDeComputadores.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorController : ControllerBase
    {
        private static readonly Random _random = new Random();

        [HttpGet]
        public IActionResult GetSensorData()
        {
            // Simulating sensor readings
            var data = new
            {
                Temperature = Math.Round(20 + (_random.NextDouble() * 20), 2), // 20 to 40 Celsius
                Humidity = Math.Round(40 + (_random.NextDouble() * 60), 2),    // 40 to 100 %
                CO2 = _random.Next(400, 1200)                                  // 400 to 1200 ppm
            };

            return Ok(data);
        }
    }
}
