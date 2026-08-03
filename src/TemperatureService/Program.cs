using Microsoft.OpenApi.Models;
using TemperatureService.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Temperature Conversion API",
        Version = "v1",
        Description = "Converts temperature values between Fahrenheit and Celsius."
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapTemperatureEndpoints();

app.Run();
