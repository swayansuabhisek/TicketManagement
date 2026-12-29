using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TicketManagement.API;

public class HealthCheck(HttpClient httpClient) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = new CancellationToken())
    {
        try
        {
            using var response = await httpClient.GetAsync("status", ct);
            
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : new HealthCheckResult(context.Registration.FailureStatus,
                    $"Gateway returned {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            return new HealthCheckResult(context.Registration.FailureStatus,
                "Gateway unreachable", ex);
        }
    }

    public static Task WriteJsonResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var body = new
        {
            api = "TicketManagement",
            status = report.Status.ToString().ToLowerInvariant(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                durationMs = e.Value.Duration.TotalMilliseconds
            }),
            totalDuration = report.TotalDuration
        };

        return JsonSerializer.SerializeAsync(
            context.Response.Body,
            body,
            cancellationToken: context.RequestAborted);
    }
}