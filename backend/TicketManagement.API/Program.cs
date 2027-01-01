using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using TicketManagement.API;
using TicketManagement.API.Middleware;
using TicketManagement.Infrastructure.Persistence;
using TicketManagement.Application.Features.Tickets.Commands;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TicketManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(CreateTicketCommand).Assembly);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseMiddleware<SecurityHeadersOptionsMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapHealthChecks("/health", new HealthCheckOptions()
{
    ResponseWriter = HealthCheck.WriteJsonResponse
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();