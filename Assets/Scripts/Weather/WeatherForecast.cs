namespace TestTabs.Weather
{
    /// <summary>
    /// Хранит доменную модель прогноза погоды для отображения в UI.
    /// </summary>
    public readonly struct WeatherForecast
    {
        public readonly int Temperature;
        public readonly string TemperatureUnit;
        public readonly string IconUrl;

        public WeatherForecast(int temperature, string temperatureUnit, string iconUrl)
        {
            Temperature = temperature;
            TemperatureUnit = temperatureUnit;
            IconUrl = iconUrl;
        }

        public string ToDisplayString()
        {
            return $"Сегодня - {Temperature}{TemperatureUnit}";
        }
    }
}
