using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using TicketManagement.API;
using TicketManagement.API.Middleware;
using TicketManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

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