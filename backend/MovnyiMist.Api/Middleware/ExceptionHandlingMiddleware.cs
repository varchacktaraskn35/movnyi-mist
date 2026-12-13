using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace MovnyiMist.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new
            {
                error = "Внутрішня помилка сервера.",
                // Той самий traceId, що й у JSON-лозі: за ним знаходимо помилку в логах
                traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier
            });

            await context.Response.WriteAsync(payload);
        }
    }
}
