using UnityEngine;

namespace TestTabs.Config
{
    /// <summary>
    /// Хранит настраиваемые балансы, интервалы и награды вкладки кликера.
    /// </summary>
    [CreateAssetMenu(menuName = "Test Assignment/Clicker Config", fileName = "ClickerConfig")]
    public sealed class ClickerConfig : ScriptableObject
    {
        [Min(0)] public int InitialCurrency = 0;
        [Min(1)] public int MaxEnergy = 1000;
        [Min(0)] public int InitialEnergy = 1000;
        [Min(1)] public int ClickEnergyCost = 1;
        [Min(1)] public int ClickReward = 1;
        [Min(0.1f)] public float AutoCollectIntervalSeconds = 3f;
        [Min(0.1f)] public float EnergyRegenIntervalSeconds = 10f;
        [Min(1)] public int EnergyRegenAmount = 10;

        private void OnValidate()
        {
            InitialEnergy = Mathf.Clamp(InitialEnergy, 0, MaxEnergy);
        }
    }
}
