using TemperatureService.Models;

namespace TemperatureService.Services;

public static class TemperatureConverter
{
    public static bool TryParseUnit(string unit, out TemperatureUnit result) =>
        Enum.TryParse(unit, ignoreCase: true, out result);

    public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5.0 / 9.0;

    public static double CelsiusToFahrenheit(double celsius) => celsius * 9.0 / 5.0 + 32;

    public static double Convert(double value, TemperatureUnit fromUnit, TemperatureUnit toUnit)
    {
        if (fromUnit == toUnit)
        {
            return value;
        }

        return fromUnit switch
        {
            TemperatureUnit.Fahrenheit => FahrenheitToCelsius(value),
            TemperatureUnit.Celsius => CelsiusToFahrenheit(value),
            _ => throw new ArgumentOutOfRangeException(nameof(fromUnit), fromUnit, "Unsupported temperature unit.")
        };
    }
}
