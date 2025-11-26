using FluentValidation;
using System.Net;
using System.Text.Json;
using CleanBackend.Application.Common.Errors;

namespace CleanBackend.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning(ex, "Validation error occurred.");

            var errors = ex.Errors.Select(e => e.ErrorMessage).ToList();

            var response = new ErrorResponse
            {
                Message = "Validation failed",
                Details = string.Join("; ", errors),
                StatusCode = (int)HttpStatusCode.BadRequest
            };

            context.Response.StatusCode = response.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception.");
            
            var response = new ErrorResponse
            {
                Message = "Internal Server Error",
                Details = context.RequestServices
                                 .GetRequiredService<IWebHostEnvironment>()
                                 .IsDevelopment()
                                 ? ex.ToString()
                                 : null,
                StatusCode = (int)HttpStatusCode.InternalServerError
            };

            context.Response.StatusCode = response.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
