using System;
using TestTabs.Config;
using UnityEngine;
using Zenject;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Хранит запас энергии, ограничивает максимум и проверяет траты.
    /// </summary>
    public sealed class EnergyModel : IEnergyModel
    {
        public event Action<int, int> Changed;

        public int Value { get; private set; }
        public int MaxValue { get; }

        [Inject]
        public EnergyModel(ClickerConfig config)
        {
            MaxValue = config.MaxEnergy;
            Value = Mathf.Clamp(config.InitialEnergy, 0, MaxValue);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
            {
                return true;
            }

            if (Value < amount)
            {
                return false;
            }

            Value -= amount;
            Changed?.Invoke(Value, MaxValue);
            return true;
        }

        public void Add(int amount)
        {
            if (amount <= 0 || Value >= MaxValue)
            {
                return;
            }

            int nextValue = Mathf.Min(MaxValue, Value + amount);

            if (nextValue == Value)
            {
                return;
            }

            Value = nextValue;
            Changed?.Invoke(Value, MaxValue);
        }
    }
}
