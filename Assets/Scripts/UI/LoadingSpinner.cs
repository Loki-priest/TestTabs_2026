using UnityEngine;

namespace TestTabs.UI
{
    /// <summary>
    /// Вращает UI-элемент загрузчика с учетом unscaled time.
    /// </summary>
    public sealed class LoadingSpinner : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = -180f;

        private void Update()
        {
            transform.Rotate(0f, 0f, degreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
