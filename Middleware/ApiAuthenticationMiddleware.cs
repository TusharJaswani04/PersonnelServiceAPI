using Microsoft.Extensions.Options;
using System.Text.Json;
using PersonnelServiceAPI.Contracts;
using PersonnelServiceAPI.Options;

namespace PersonnelServiceAPI.Middleware;

public sealed class ApiAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiAuthenticationMiddleware> _logger;
    private readonly ApiAuthenticationOptions _authenticationOptions;

    public ApiAuthenticationMiddleware(
        RequestDelegate next,
        ILogger<ApiAuthenticationMiddleware> logger,
        IOptions<ApiAuthenticationOptions> authenticationOptions)
    {
        _next = next;
        _logger = logger;
        _authenticationOptions = authenticationOptions.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authorizationHeader = context.Request.Headers.Authorization.ToString();
        var expectedHeaderValue = $"Bearer {_authenticationOptions.BearerToken}";

        if (!string.Equals(authorizationHeader, expectedHeaderValue, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            _logger.LogWarning(
                "Unauthorized request for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var payload = JsonSerializer.Serialize(new ApiErrorResponse("Unauthorized. Provide a valid bearer token."));
            await context.Response.WriteAsync(payload);
            return;
        }

        await _next(context);
    }
}