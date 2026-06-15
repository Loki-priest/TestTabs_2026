using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Config;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Периодически восстанавливает энергию кликера.
    /// </summary>
    public sealed class EnergyRegenerator : IInitializable, IDisposable
    {
        private readonly IEnergyModel _energyModel;
        private readonly ClickerConfig _config;
        private CancellationTokenSource _cts;

        [Inject]
        public EnergyRegenerator(IEnergyModel energyModel, ClickerConfig config)
        {
            _energyModel = energyModel;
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
                TimeSpan delay = TimeSpan.FromSeconds(_config.EnergyRegenIntervalSeconds);

                while (!cancellationToken.IsCancellationRequested)
                {
                    await UniTask.Delay(delay, cancellationToken: cancellationToken);
                    _energyModel.Add(_config.EnergyRegenAmount);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
