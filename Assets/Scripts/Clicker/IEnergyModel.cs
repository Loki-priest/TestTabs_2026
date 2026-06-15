using System;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Описывает модель энергии кликера.
    /// </summary>
    public interface IEnergyModel
    {
        event Action<int, int> Changed;
        int Value { get; }
        int MaxValue { get; }
        bool TrySpend(int amount);
        void Add(int amount);
    }
}
