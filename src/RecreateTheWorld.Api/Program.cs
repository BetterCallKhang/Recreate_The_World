using System.Reflection;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "Recreate The World API",
            Version = "0.1.0",
            Description = "Tài liệu API sinh từ code bằng Swashbuckle.",
            License = new OpenApiLicense { Name = "Proprietary" },
        }
    );

    options.AddServer(
        new OpenApiServer { Url = "http://localhost:5000", Description = "Dev local (HTTP)" }
    );
    options.AddServer(
        new OpenApiServer { Url = "https://localhost:5000", Description = "Dev local (HTTPS)" }
    );
    options.AddServer(
        new OpenApiServer { Url = "http://localhost:5001", Description = "Test API local (HTTP)" }
    );
    options.AddServer(
        new OpenApiServer { Url = "https://localhost:5001", Description = "Test API local (HTTPS)" }
    );

    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Recreate The World API v1");
    });
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing",
    "Bracing",
    "Chilly",
    "Cool",
    "Mild",
    "Warm",
    "Balmy",
    "Hot",
    "Sweltering",
    "Scorching",
};

app.MapGet(
        "/weatherforecast",
        () =>
        {
            var forecast = Enumerable
                .Range(1, 5)
                .Select(index => new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
                .ToArray();
            return forecast;
        }
    )
    .WithName("GetWeatherForecast")
    .WithTags("Weather")
    .WithSummary("Lấy dự báo thời tiết mẫu.")
    .Produces<WeatherForecast[]>(StatusCodes.Status200OK);

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
