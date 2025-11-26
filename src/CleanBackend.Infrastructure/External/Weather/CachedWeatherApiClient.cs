using CleanBackend.Application.External.Weather;
using CleanBackend.Application.External.Weather.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace CleanBackend.Infrastructure.External.Weather;

public class CachedWeatherApiClient(IWeatherApiClient inner, IMemoryCache cache) : IWeatherApiClient
{
    public async Task<WeatherResultDto?> GetWeatherAsync(double lat, double lon)
    {
        var key = $"weather:{lat}:{lon}";

        if (cache.TryGetValue(key, out WeatherResultDto? cached))
        {
            return cached;
        }

        var result = await inner.GetWeatherAsync(lat, lon);

        if (result != null)
        {
            cache.Set(key, result, TimeSpan.FromMinutes(10) );
        }

        return result;
    }
}