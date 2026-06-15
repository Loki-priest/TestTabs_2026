using System;
using TestTabs.Config;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Выполняет основное действие кликера: тратит энергию и начисляет валюту.
    /// </summary>
    public sealed class ClickerController
    {
        private readonly ICurrencyModel _currencyModel;
        private readonly IEnergyModel _energyModel;
        private readonly ClickerConfig _config;

        public event Action ClickCollected;
        public event Action ClickRejected;

        [Inject]
        public ClickerController(ICurrencyModel currencyModel, IEnergyModel energyModel, ClickerConfig config)
        {
            _currencyModel = currencyModel;
            _energyModel = energyModel;
            _config = config;
        }

        public bool TryCollect()
        {
            if (!_energyModel.TrySpend(_config.ClickEnergyCost))
            {
                ClickRejected?.Invoke();
                return false;
            }

            _currencyModel.Add(_config.ClickReward);
            ClickCollected?.Invoke();
            return true;
        }
    }
}
