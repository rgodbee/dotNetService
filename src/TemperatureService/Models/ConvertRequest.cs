namespace TemperatureService.Models;

// FromUnit/ToUnit are strings, not TemperatureUnit, so invalid values get a descriptive 400 instead of a generic model-binding failure.
public record ConvertRequest(double Value, string FromUnit, string ToUnit);
