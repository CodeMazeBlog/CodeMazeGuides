namespace StringFormattableString
{
    public class TemperatureFormat : IFormattable
    {
        private double _temperatureValue;

        public TemperatureFormat(double temperatureValue)
        {
            _temperatureValue = temperatureValue;
        }

        public string ToString(string? format, IFormatProvider? formatProvider) => format switch
        {
            "F" => string.Create(formatProvider, $"{_temperatureValue * 9 / 5 + 32} F"),
            "K" => string.Create(formatProvider, $"{_temperatureValue + 273.15} K"),
            _ => string.Create(formatProvider, $"{_temperatureValue} C")
        };
    }
}