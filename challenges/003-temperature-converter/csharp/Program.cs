#!/usr/bin/env dotnet

TemperatureConverter converter = new TemperatureConverter();


Console.WriteLine($"Please insert a temperature in celsius");
ReadInput(input =>
{
    Console.WriteLine($"Please insert a temperature in celsius");
    if (!double.TryParse(input, out double value))
    {
        Console.WriteLine("Invalid temperature.");
        return;
    }

    converter.FromCelsius(value);

    Console.WriteLine($"Kelvin: {converter.ToKelvin():F4}");
    Console.WriteLine($"Reaumur: {converter.ToReaumur():F4}");
    Console.WriteLine($"Delisle: {converter.ToDelisle()}");
    Console.WriteLine($"Romer: {converter.ToRomer()}");
    Console.WriteLine($"Celsius: {converter.ToCelsius():F4}");
    Console.WriteLine($"Fahrenheit: {converter.ToFahrenheit():F4}");
});

void ReadInput(Action<string?> action)
{
    while (true)
    {
        Console.Write("\n>> ");
        string? result = Console.ReadLine();

        if (result == "exit") break;

        if (result is null) continue;

        action(result);
    }
}

class TemperatureConverter
{
    private double temperatureInKelvins;

    public TemperatureConverter FromCelsius(double celsius)
    {
        temperatureInKelvins = celsius + 273.15;
        return this;
    }

    public double ToCelsius() =>
        temperatureInKelvins - 273.15;

    public TemperatureConverter FromFahrenheit(double fahrenheit)
    {
        temperatureInKelvins = (fahrenheit - 32) * 5d / 9d + 273.15;
        return this;
    }

    public double ToFahrenheit() =>
        (temperatureInKelvins - 273.15) * 9d / 5d + 32;

    public TemperatureConverter FromKelvin(double kelvin)
    {
        temperatureInKelvins = kelvin;
        return this;
    }

    public double ToKelvin() =>
        temperatureInKelvins;

    public TemperatureConverter FromDelisle(double delisle)
    {
        temperatureInKelvins = 373.15 - (2d / 3d) * delisle;
        return this;
    }

    public double ToDelisle() =>
        (373.15 - temperatureInKelvins) * 1.5;

    public TemperatureConverter FromReaumur(double reaumur)
    {
        temperatureInKelvins = reaumur * 1.25 + 273.15;
        return this;
    }

    public double ToReaumur() =>
        (temperatureInKelvins - 273.15) / 1.25;

    public TemperatureConverter FromRomer(double romer)
    {
        temperatureInKelvins = (romer - 7.5) * (40d / 21d) + 273.15;
        return this;
    }

    public double ToRomer() =>
        (temperatureInKelvins - 273.15) * (21d / 40d) + 7.5;
}