using System.Text.Json.Serialization;
using ConferenceManager.Api.Middleware;
using ConferenceManager.Infrastructure;
using ConferenceManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ConferenceManager API",
        Version = "v1",
        Description = "Модуль управления конференциями: конференции, площадки, комитеты, " +
                      "состав комитетов и ключевые даты."
    });
});

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Применение миграций и создание файла базы данных при старте.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ConferenceDbContext>();

    var connectionString = builder.Configuration.GetConnectionString("Default") ?? string.Empty;
    if (connectionString.Contains("Data Source="))
    {
        var file = connectionString.Replace("Data Source=", string.Empty).Trim();
        var directory = Path.GetDirectoryName(Path.GetFullPath(file));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    dbContext.Database.Migrate();
}

app.UseMiddleware<DomainExceptionMiddleware>();
app.UseCors();

app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "ConferenceManager API v1"));

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
