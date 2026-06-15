using System;

namespace TestTabs.Weather
{
    /// <summary>
    /// Преобразует DTO weather.gov в доменную модель прогноза.
    /// </summary>
    public static class WeatherGovMapper
    {
        public static WeatherForecast Map(WeatherGovForecastDto dto)
        {
            if (dto?.properties?.periods == null || dto.properties.periods.Length == 0)
            {
                throw new InvalidOperationException("Weather forecast has no periods.");
            }

            WeatherGovPeriodDto today = dto.properties.periods[0];
            return new WeatherForecast(today.temperature, today.temperatureUnit, today.icon);
        }
    }
}
