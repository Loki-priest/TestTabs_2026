using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Config;
using TestTabs.Core;
using TestTabs.Core.Networking;
using UnityEngine;
using Zenject;

namespace TestTabs.Weather
{
    /// <summary>
    /// Управляет жизненным циклом вкладки погоды, периодическими запросами и отменой при выходе.
    /// </summary>
    public sealed class WeatherPresenter : IActivatableTab, IDisposable
    {
        private readonly WeatherView _view;
        private readonly IWeatherService _weatherService;
        private readonly IRequestQueue _requestQueue;
        private readonly WeatherConfig _config;

        private bool _isActive;
        private CancellationTokenSource _tabCts;

        [Inject]
        public WeatherPresenter(WeatherView view, IWeatherService weatherService, IRequestQueue requestQueue, WeatherConfig config)
        {
            _view = view;
            _weatherService = weatherService;
            _requestQueue = requestQueue;
            _config = config;
        }

        public void Enter()
        {
            _isActive = true;
            _view.Clear();
            _tabCts = new CancellationTokenSource();
            RunRefreshLoopAsync(_tabCts.Token).Forget();
        }

        public void Exit()
        {
            _isActive = false;
            CancelTabRequests();
            _view.Clear();
        }

        public void Dispose()
        {
            CancelTabRequests();
        }

        private async UniTaskVoid RunRefreshLoopAsync(CancellationToken cancellationToken)
        {
            try
            {
                TimeSpan refreshDelay = TimeSpan.FromSeconds(_config.RefreshIntervalSeconds);

                while (!cancellationToken.IsCancellationRequested)
                {
                    float refreshStartedAt = Time.realtimeSinceStartup;
                    await LoadForecastAsync(cancellationToken);
                    float elapsed = Time.realtimeSinceStartup - refreshStartedAt;
                    float remainingDelay = Mathf.Max(0f, (float)refreshDelay.TotalSeconds - elapsed);

                    if (remainingDelay > 0f)
                    {
                        await UniTask.Delay(TimeSpan.FromSeconds(remainingDelay), cancellationToken: cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTask LoadForecastAsync(CancellationToken cancellationToken)
        {
            if (!_isActive)
            {
                return;
            }

            _view.ShowLoading(true);

            try
            {
                WeatherForecast forecast = await _weatherService.GetForecastAsync(this, cancellationToken);

                if (!_isActive || cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                _view.ShowLoading(false);
                _view.SetError(string.Empty);
                _view.SetForecast(forecast.ToDisplayString());

                await LoadIconAsync(forecast.IconUrl, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (ApiRequestException exception)
            {
                ShowErrorIfActive($"Weather request failed ({exception.ResponseCode}): {exception.Message}");
            }
            catch (Exception exception)
            {
                ShowErrorIfActive(exception.Message);
            }
        }

        private async UniTask LoadIconAsync(string iconUrl, CancellationToken cancellationToken)
        {
            try
            {
                Texture2D texture = await _weatherService.GetIconAsync(iconUrl, this, cancellationToken);

                if (_isActive && !cancellationToken.IsCancellationRequested)
                {
                    _view.SetIcon(texture);
                }
                else if (texture != null)
                {
                    UnityEngine.Object.Destroy(texture);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                ShowErrorIfActive(exception.Message);
            }
        }

        private void ShowErrorIfActive(string error)
        {
            if (!_isActive)
            {
                return;
            }

            _view.ShowLoading(false);
            _view.SetError(error);
        }

        private void CancelTabRequests()
        {
            if (_tabCts != null)
            {
                _tabCts.Cancel();
                _tabCts.Dispose();
                _tabCts = null;
            }

            _requestQueue.CancelActiveAndRemoveQueuedByOwner(this);
        }
    }
}
