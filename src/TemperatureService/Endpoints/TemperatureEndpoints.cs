using TemperatureService.Models;

namespace TemperatureService.Endpoints;

public static class TemperatureEndpoints
{
    public static IEndpointRouteBuilder MapTemperatureEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/temperature/convert", (ConvertRequest request) =>
        {
            if (!Services.TemperatureConverter.TryParseUnit(request.FromUnit, out var fromUnit))
            {
                return Results.BadRequest(new { message = $"Unsupported fromUnit '{request.FromUnit}'. Expected 'Fahrenheit' or 'Celsius'." });
            }

            if (!Services.TemperatureConverter.TryParseUnit(request.ToUnit, out var toUnit))
            {
                return Results.BadRequest(new { message = $"Unsupported toUnit '{request.ToUnit}'. Expected 'Fahrenheit' or 'Celsius'." });
            }

            var convertedValue = Services.TemperatureConverter.Convert(request.Value, fromUnit, toUnit);

            return Results.Ok(new ConvertResponse(request.Value, request.FromUnit, request.ToUnit, convertedValue));
        })
        .WithName("ConvertTemperature")
        .WithSummary("Converts a temperature value between Fahrenheit and Celsius")
        .WithDescription("Accepts a value and its source/target units (\"Fahrenheit\" or \"Celsius\") and returns the converted value.")
        .Produces<ConvertResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        return app;
    }
}
