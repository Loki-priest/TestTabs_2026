using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TestTabs.UI.Popup
{
    /// <summary>
    /// Отображает общее popup-окно с заголовком и описанием.
    /// </summary>
    public sealed class InfoPopupView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI descriptionLabel;
        [SerializeField] private Button okButton;
        [SerializeField] private RectTransform layoutRoot;

        private void Awake()
        {
            if (okButton != null)
            {
                okButton.onClick.AddListener(Hide);
            }

            Hide();
        }

        private void OnDestroy()
        {
            if (okButton != null)
            {
                okButton.onClick.RemoveListener(Hide);
            }
        }

        public void Show(string title, string description)
        {
            if (titleLabel != null)
            {
                titleLabel.text = title;
            }

            if (descriptionLabel != null)
            {
                descriptionLabel.text = description;
            }

            gameObject.SetActive(true);

            if (layoutRoot != null)
            {
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
