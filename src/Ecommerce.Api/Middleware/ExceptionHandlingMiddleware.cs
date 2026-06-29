using System.Net;
using System.Text.Json;
using Ecommerce.Domain.Exceptions;
using FluentValidation;

namespace Ecommerce.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, message, errors) = exception switch
        {
            ValidationException validation => (
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
                validation.Errors
                    .GroupBy(failure => failure.PropertyName)
                    .ToDictionary(
                        propertyGroup => propertyGroup.Key,
                        propertyGroup => propertyGroup.Select(failure => failure.ErrorMessage).ToArray())),

            DomainException domain => (HttpStatusCode.BadRequest, domain.Message, null),
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, null),
            UnauthorizedException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, null),

            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", null)
        };

        if (status == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception for request {Path}", context.Request.Path);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var payload = new
        {
            status = (int)status,
            message,
            errors,
        };

        var options = new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, options));
    }
}
