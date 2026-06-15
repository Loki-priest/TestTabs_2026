using UnityEngine;

namespace TestTabs.Config
{
    /// <summary>
    /// Хранит настройки Dog API и ограничения списка пород.
    /// </summary>
    [CreateAssetMenu(menuName = "Test Assignment/Dog API Config", fileName = "DogApiConfig")]
    public sealed class DogApiConfig : ScriptableObject
    {
        public string BaseUrl = "https://dogapi.dog/api/v2";
        [Min(1)] public int MaxBreedsToShow = 10;
        public string UserAgent = "Loki";
        [Min(1)] public int RequestTimeoutSeconds = 15;
    }
}
