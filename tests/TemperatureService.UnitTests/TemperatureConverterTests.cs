using TemperatureService.Models;
using TemperatureService.Services;
using Xunit;

namespace TemperatureService.UnitTests;

public class TemperatureConverterTests
{
    [Theory]
    [InlineData(32, 0)]
    [InlineData(212, 100)]
    [InlineData(-40, -40)]
    public void FahrenheitToCelsius_ReturnsExpectedValue(double fahrenheit, double expectedCelsius)
    {
        var result = TemperatureConverter.FahrenheitToCelsius(fahrenheit);

        Assert.Equal(expectedCelsius, result, precision: 6);
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    public void CelsiusToFahrenheit_ReturnsExpectedValue(double celsius, double expectedFahrenheit)
    {
        var result = TemperatureConverter.CelsiusToFahrenheit(celsius);

        Assert.Equal(expectedFahrenheit, result, precision: 6);
    }

    [Theory]
    [InlineData(212, TemperatureUnit.Fahrenheit, TemperatureUnit.Celsius, 100)]
    [InlineData(100, TemperatureUnit.Celsius, TemperatureUnit.Fahrenheit, 212)]
    [InlineData(50, TemperatureUnit.Fahrenheit, TemperatureUnit.Fahrenheit, 50)]
    [InlineData(50, TemperatureUnit.Celsius, TemperatureUnit.Celsius, 50)]
    public void Convert_ReturnsExpectedValue(double value, TemperatureUnit fromUnit, TemperatureUnit toUnit, double expected)
    {
        var result = TemperatureConverter.Convert(value, fromUnit, toUnit);

        Assert.Equal(expected, result, precision: 6);
    }

    [Theory]
    [InlineData("Fahrenheit", TemperatureUnit.Fahrenheit)]
    [InlineData("celsius", TemperatureUnit.Celsius)]
    [InlineData("CELSIUS", TemperatureUnit.Celsius)]
    public void TryParseUnit_AcceptsKnownUnitsCaseInsensitively(string unit, TemperatureUnit expected)
    {
        var parsed = TemperatureConverter.TryParseUnit(unit, out var result);

        Assert.True(parsed);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Kelvin")]
    [InlineData("")]
    [InlineData("not-a-unit")]
    public void TryParseUnit_RejectsUnknownUnits(string unit)
    {
        var parsed = TemperatureConverter.TryParseUnit(unit, out _);

        Assert.False(parsed);
    }
}
