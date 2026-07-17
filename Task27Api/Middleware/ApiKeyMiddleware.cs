using System.Text.Json;

namespace Task27Api.Middleware;

public class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    private const string GuardedPathPrefix = "/api/public";

    private static readonly Dictionary<string, string> ValidApiKeys = new()
    {
        ["a1b2c3d4-e5f6-4a1b-9c2d-111111111111"] = "InternalDashboard",
        ["b2c3d4e5-f6a7-4b2c-9d3e-222222222222"] = "PartnerIntegration"
    };

    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments(GuardedPathPrefix))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedKey) ||
            !ValidApiKeys.ContainsKey(providedKey.ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = "Missing or invalid API key." }));
            return;
        }

        await _next(context);
    }
}
