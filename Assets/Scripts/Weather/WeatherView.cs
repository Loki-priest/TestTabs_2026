using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TestTabs.Weather
{
    /// <summary>
    /// Отображает состояние вкладки погоды: загрузчик, ошибку, прогноз и иконку.
    /// </summary>
    public sealed class WeatherView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI forecastLabel;
        [SerializeField] private RawImage iconImage;
        [SerializeField] private GameObject loader;
        [SerializeField] private TextMeshProUGUI errorLabel;

        private Texture2D _currentIconTexture;

        public void ShowLoading(bool isLoading)
        {
            if (loader != null)
            {
                loader.SetActive(isLoading);
            }
        }

        public void SetForecast(string text)
        {
            if (forecastLabel != null)
            {
                forecastLabel.text = text;
            }
        }

        public void SetIcon(Texture2D texture)
        {
            if (iconImage == null)
            {
                return;
            }

            ReleaseCurrentIconTexture(texture);
            _currentIconTexture = texture;
            iconImage.texture = _currentIconTexture;
            iconImage.enabled = texture != null;
        }

        public void SetError(string message)
        {
            if (errorLabel == null)
            {
                return;
            }

            errorLabel.text = message;
            errorLabel.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }

        public void Clear()
        {
            SetError(string.Empty);
            SetIcon(null);
            ShowLoading(false);
        }

        private void OnDestroy()
        {
            ReleaseCurrentIconTexture(null);
        }

        private void ReleaseCurrentIconTexture(Texture2D nextTexture)
        {
            if (_currentIconTexture == null || _currentIconTexture == nextTexture)
            {
                return;
            }

            Destroy(_currentIconTexture);
            _currentIconTexture = null;
        }
    }
}
