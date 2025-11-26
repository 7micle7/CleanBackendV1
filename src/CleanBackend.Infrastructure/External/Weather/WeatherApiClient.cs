using System.Text.Json;
using CleanBackend.Application.External.Weather;
using CleanBackend.Application.External.Weather.Dtos;

namespace CleanBackend.Infrastructure.External.Weather;

public class WeatherApiClient(HttpClient http) : IWeatherApiClient
{
    public async Task<WeatherResultDto?> GetWeatherAsync(double lat, double lon)
    {
        var url = $"v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";

        var response = await http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync();
        var json = await JsonDocument.ParseAsync(stream);

        var current = json.RootElement.GetProperty("current_weather");

        return new WeatherResultDto
        {
            Temperature = current.GetProperty("temperature").GetDouble(),
            WindSpeed = current.GetProperty("windspeed").GetDouble(),
            Time = current.GetProperty("time").GetString() ?? ""
        };
    }
}