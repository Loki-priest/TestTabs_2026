using System;
using TestTabs.Core;
using TestTabs.Config;
using TestTabs.Vfx;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Связывает модель, контроллер и представление вкладки кликера.
    /// </summary>
    public sealed class ClickerPresenter : IInitializable, IDisposable, IActivatableTab
    {
        private readonly ClickerView _view;
        private readonly ICurrencyModel _currencyModel;
        private readonly IEnergyModel _energyModel;
        private readonly ClickerController _clickerController;
        private readonly CurrencyFlyVfxPool _currencyFlyVfxPool;
        private readonly ClickerConfig _config;

        [Inject]
        public ClickerPresenter(
            ClickerView view,
            ICurrencyModel currencyModel,
            IEnergyModel energyModel,
            ClickerController clickerController,
            CurrencyFlyVfxPool currencyFlyVfxPool,
            ClickerConfig config)
        {
            _view = view;
            _currencyModel = currencyModel;
            _energyModel = energyModel;
            _clickerController = clickerController;
            _currencyFlyVfxPool = currencyFlyVfxPool;
            _config = config;
        }

        public void Initialize()
        {
            _view.Initialize();
            _view.ClickRequested += OnClickRequested;
            _currencyModel.Changed += OnCurrencyChanged;
            _energyModel.Changed += OnEnergyChanged;
            _clickerController.ClickCollected += OnClickCollected;

            _view.SetCurrency(_currencyModel.Value);
            _view.SetEnergy(_energyModel.Value, _energyModel.MaxValue);
        }

        public void Dispose()
        {
            _view.ClickRequested -= OnClickRequested;
            _currencyModel.Changed -= OnCurrencyChanged;
            _energyModel.Changed -= OnEnergyChanged;
            _clickerController.ClickCollected -= OnClickCollected;
            _view.Dispose();
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        private void OnClickRequested()
        {
            _clickerController.TryCollect();
        }

        private void OnCurrencyChanged(int value)
        {
            _view.SetCurrency(value);
        }

        private void OnEnergyChanged(int value, int maxValue)
        {
            _view.SetEnergy(value, maxValue);
        }

        private void OnClickCollected()
        {
            if (!_view.IsVisible)
            {
                return;
            }

            _view.PlayClickFeedback();
            _currencyFlyVfxPool.Play(_view.CurrencyFlyStartPosition, _view.CurrencyFlyEndPosition, $"+{_config.ClickReward}");
        }
    }
}
