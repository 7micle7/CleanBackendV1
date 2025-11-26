using CleanBackend.Application.External.Weather.Dtos;

namespace CleanBackend.Application.External.Weather;

public interface IWeatherApiClient
{
    Task<WeatherResultDto?> GetWeatherAsync(double lat, double lon);
}