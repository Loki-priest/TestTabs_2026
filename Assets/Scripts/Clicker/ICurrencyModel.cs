using System;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Описывает модель валюты кликера.
    /// </summary>
    public interface ICurrencyModel
    {
        event Action<int> Changed;
        int Value { get; }
        void Add(int amount);
    }
}
