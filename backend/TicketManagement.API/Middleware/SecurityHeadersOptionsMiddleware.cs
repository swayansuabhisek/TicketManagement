namespace TicketManagement.API.Middleware;

public class SecurityHeadersOptionsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityHeadersOptionsMiddleware> _logger;

    public SecurityHeadersOptionsMiddleware(RequestDelegate next, ILogger<SecurityHeadersOptionsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";

        await _next(context);
            
    }
}