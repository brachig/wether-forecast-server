using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        private static readonly List<WeatherForecast> _forecasts = new List<WeatherForecast>
        {
            new WeatherForecast {Id=1, Date = DateOnly.FromDateTime(DateTime.Now), TemperatureC = 25, Summary = "Sunny" },
            new WeatherForecast {Id=2, Date =DateOnly.FromDateTime(DateTime.Now), TemperatureC = 18, Summary = "Cloudy" }
        };

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_forecasts);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
            if (forecast == null)
                return NotFound();

            return Ok(forecast);
        }

        [HttpPost]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            forecast.Id = _forecasts.Any() ? _forecasts.Max(f => f.Id) + 1 : 1;
            _forecasts.Add(forecast);
            return Ok(forecast);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] WeatherForecast forecast)
        {
            var existing = _forecasts.FirstOrDefault(f => f.Id == id);
            if (existing == null)
                return NotFound();

            existing.Date = forecast.Date;
            existing.TemperatureC = forecast.TemperatureC;
            existing.Summary = forecast.Summary;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
            if (forecast == null)
                return NotFound();

            _forecasts.Remove(forecast);
            return NoContent();
        }

    }
}
