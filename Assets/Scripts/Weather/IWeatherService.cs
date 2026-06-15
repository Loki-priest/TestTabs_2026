using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TestTabs.Weather
{
    /// <summary>
    /// Предоставляет асинхронный доступ к прогнозу погоды и его иконке.
    /// </summary>
    public interface IWeatherService
    {
        UniTask<WeatherForecast> GetForecastAsync(object owner, CancellationToken cancellationToken);
        UniTask<Texture2D> GetIconAsync(string iconUrl, object owner, CancellationToken cancellationToken);
    }
}
