using TMPro;
using UnityEngine;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Отображает состояние вкладки пород собак: загрузчик списка и ошибку.
    /// </summary>
    public sealed class BreedsView : MonoBehaviour
    {
        [SerializeField] private GameObject listLoader;
        [SerializeField] private TextMeshProUGUI errorLabel;

        public void ShowListLoader(bool isVisible)
        {
            if (listLoader != null)
            {
                listLoader.SetActive(isVisible);
            }
        }

        public void SetError(string text)
        {
            if (errorLabel == null)
            {
                return;
            }

            errorLabel.text = text;
            errorLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void Clear()
        {
            ShowListLoader(false);
            SetError(string.Empty);
        }
    }
}
