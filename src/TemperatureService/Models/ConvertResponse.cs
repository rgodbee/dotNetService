namespace TemperatureService.Models;

public record ConvertResponse(double Value, string FromUnit, string ToUnit, double ConvertedValue);
