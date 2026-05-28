using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace LegacyEcommerce.Modern.Web.Middleware;

/// <summary>
/// Global exception handling middleware.
/// Replaces Application_Error in Global.asax with structured error responses.
/// </summary>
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred. TraceId: {TraceId}", Activity.Current?.Id ?? context.TraceIdentifier);

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            if (context.Request.Headers.Accept.Any(h => h != null && h.Contains("application/json")))
            {
                context.Response.ContentType = "application/json";
                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc7807",
                    title = "An unexpected error occurred",
                    status = 500,
                    traceId = context.TraceIdentifier,
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            }
            else
            {
                context.Response.Redirect("/Error");
            }
        }
    }
}
