using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Config;
using TestTabs.Core.Networking;
using UnityEngine;
using Zenject;

namespace TestTabs.Weather
{
    /// <summary>
    /// Ставит в сетевую очередь запросы прогноза погоды и иконок weather.gov.
    /// </summary>
    public sealed class WeatherService : IWeatherService
    {
        public const string ForecastRequestKey = "weather.forecast";
        public const string IconRequestKey = "weather.icon";

        private readonly IRequestQueue _requestQueue;
        private readonly WeatherConfig _config;

        [Inject]
        public WeatherService(IRequestQueue requestQueue, WeatherConfig config)
        {
            _requestQueue = requestQueue;
            _config = config;
        }

        public UniTask<WeatherForecast> GetForecastAsync(object owner, CancellationToken cancellationToken)
        {
            JsonGetRequest<WeatherGovForecastDto, WeatherForecast> request = new JsonGetRequest<WeatherGovForecastDto, WeatherForecast>(
                _config.ForecastUrl,
                WeatherGovMapper.Map,
                CreateHeaders(),
                _config.RequestTimeoutSeconds);

            return _requestQueue.EnqueueAsync(request, owner, ForecastRequestKey, cancellationToken);
        }

        public UniTask<Texture2D> GetIconAsync(string iconUrl, object owner, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(iconUrl))
            {
                throw new ArgumentException("Weather icon url is empty.", nameof(iconUrl));
            }

            TextureGetRequest request = new TextureGetRequest(iconUrl, CreateHeaders(), _config.RequestTimeoutSeconds);
            return _requestQueue.EnqueueAsync(request, owner, IconRequestKey, cancellationToken);
        }

        private Dictionary<string, string> CreateHeaders()
        {
            return new Dictionary<string, string>
            {
                { "User-Agent", _config.UserAgent },
                { "Accept", "application/geo+json, application/json" }
            };
        }
    }
}
