using CleanBackend.Application.External.Weather;
using Microsoft.AspNetCore.Mvc;

namespace CleanBackend.Api.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController(IWeatherService service) : ControllerBase
{
    [HttpGet("coordinates")]
    public async Task<IActionResult> GetByCoordinates(double lat, double lon)
    {
        var weather = await service.GetWeatherByCoordinatesAsync(lat, lon);
        
        return weather is null ? NotFound() : Ok(weather);
    }
}