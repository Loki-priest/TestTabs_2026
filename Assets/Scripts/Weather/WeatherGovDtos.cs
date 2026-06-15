using System;

namespace TestTabs.Weather
{
    /// <summary>
    /// DTO ответа weather.gov с прогнозом.
    /// </summary>
    [Serializable]
    public sealed class WeatherGovForecastDto
    {
        public WeatherGovPropertiesDto properties;
    }

    /// <summary>
    /// DTO контейнера свойств прогноза weather.gov.
    /// </summary>
    [Serializable]
    public sealed class WeatherGovPropertiesDto
    {
        public WeatherGovPeriodDto[] periods;
    }

    /// <summary>
    /// DTO одного периода прогноза weather.gov.
    /// </summary>
    [Serializable]
    public sealed class WeatherGovPeriodDto
    {
        public string name;
        public int temperature;
        public string temperatureUnit;
        public string icon;
    }
}
