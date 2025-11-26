using CleanBackend.Application.Common.Security;
using CleanBackend.Application.External.Weather;
using CleanBackend.Application.Interfaces;
using CleanBackend.Infrastructure.External;
using CleanBackend.Infrastructure.External.Weather;
using CleanBackend.Infrastructure.Persistence;
using CleanBackend.Infrastructure.Repositories;
using CleanBackend.Infrastructure.Repositories.Base;
using CleanBackend.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanBackend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
        
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        
        services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://api.open-meteo.com/");
        });
        
        services.AddScoped<IWeatherService, WeatherService>();
        services.Decorate<IWeatherApiClient, CachedWeatherApiClient>();
        
        return services;
    }
}