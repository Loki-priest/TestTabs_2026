using UnityEngine;

namespace TestTabs.Config
{
    /// <summary>
    /// Хранит настройки запроса прогноза погоды и его периодического обновления.
    /// </summary>
    [CreateAssetMenu(menuName = "Test Assignment/Weather Config", fileName = "WeatherConfig")]
    public sealed class WeatherConfig : ScriptableObject
    {
        public string ForecastUrl = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";
        [Min(0.1f)] public float RefreshIntervalSeconds = 5f;
        public string UserAgent = "Loki";
        [Min(1)] public int RequestTimeoutSeconds = 15;
    }
}
