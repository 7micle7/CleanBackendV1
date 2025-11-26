using CleanBackend.Application.External.Weather.Dtos;

namespace CleanBackend.Application.External.Weather;

public interface IWeatherService
{
    Task<WeatherResultDto?> GetWeatherByCoordinatesAsync(double lat, double lon);
}