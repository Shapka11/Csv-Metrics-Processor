using Cmp.Presentation.Http;
using Application;
using Application.Contracts.Options;
using Cmp.Parser;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddOptions<MeasurementOptions>()
    .Bind(builder.Configuration.GetSection("MeasurementSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddDbContext<MetricsDbContext>(options => options.UseNpgsql(connectionString))
    .AddApplication()
    .AddInfrastructurePersistence()
    .AddInfrastructureParsing()
    .AddPresentationHttp();

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<MetricsDbContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка миграции: {ex.Message}");
    }
}

app.MapControllers();

app.Run();