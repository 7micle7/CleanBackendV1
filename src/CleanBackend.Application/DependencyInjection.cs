using CleanBackend.Application.Common.Behaviors;
using CleanBackend.Application.Common.Security;
using CleanBackend.Application.Users.Commands.CreateUser;
using CleanBackend.Application.Users.Mappings;
using CleanBackend.Application.Users.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CleanBackend.Application;

public static  class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(typeof(CreateUserCommand).Assembly);
        services.AddAutoMapper(typeof(UserProfile).Assembly);
        
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPasswordHashStrategy, PasswordHashStrategy>();
        services.AddScoped<IAuthService, AuthService>();
        
        services.AddValidatorsFromAssembly(typeof(CreateUserCommandValidator).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
}