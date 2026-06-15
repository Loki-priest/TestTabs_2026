using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Config;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Периодически запускает автосбор валюты через контроллер кликера.
    /// </summary>
    public sealed class AutoCollector : IInitializable, IDisposable
    {
        private readonly ClickerController _clickerController;
        private readonly ClickerConfig _config;
        private CancellationTokenSource _cts;

        [Inject]
        public AutoCollector(ClickerController clickerController, ClickerConfig config)
        {
            _clickerController = clickerController;
            _config = config;
        }

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            RunAsync(_cts.Token).Forget();
        }

        public void Dispose()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }

        private async UniTaskVoid RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                TimeSpan delay = TimeSpan.FromSeconds(_config.AutoCollectIntervalSeconds);

                while (!cancellationToken.IsCancellationRequested)
                {
                    await UniTask.Delay(delay, cancellationToken: cancellationToken);
                    _clickerController.TryCollect();
                }
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
