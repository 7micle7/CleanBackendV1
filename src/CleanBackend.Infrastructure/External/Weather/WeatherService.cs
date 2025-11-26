using CleanBackend.Application.External.Weather;
using CleanBackend.Application.External.Weather.Dtos;

namespace CleanBackend.Infrastructure.External.Weather;

public class WeatherService(IWeatherApiClient client) : IWeatherService
{
    public async Task<WeatherResultDto?> GetWeatherByCoordinatesAsync(double lat, double lon)
    {
        return await client.GetWeatherAsync(lat, lon);
    }
}