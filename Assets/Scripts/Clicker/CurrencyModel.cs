using System;
using TestTabs.Config;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Хранит текущее количество валюты и сообщает об изменениях.
    /// </summary>
    public sealed class CurrencyModel : ICurrencyModel
    {
        public event Action<int> Changed;
        public int Value { get; private set; }

        [Inject]
        public CurrencyModel(ClickerConfig config)
        {
            Value = config.InitialCurrency;
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Value += amount;
            Changed?.Invoke(Value);
        }
    }
}
