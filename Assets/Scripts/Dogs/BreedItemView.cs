using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Отображает одну породу в списке и сообщает о выборе пользователя.
    /// </summary>
    public sealed class BreedItemView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private GameObject loader;

        private DogBreed _breed;
        private bool _isInitialized;

        public event Action<BreedItemView, DogBreed> Clicked;

        public DogBreed Breed => _breed;

        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            button.onClick.AddListener(OnClicked);
        }

        public void Dispose()
        {
            if (!_isInitialized)
            {
                return;
            }

            button.onClick.RemoveListener(OnClicked);
            _isInitialized = false;
        }

        public void SetData(int index, DogBreed breed)
        {
            _breed = breed;
            titleLabel.text = $"{index} - {breed.Name}";
            SetLoading(false);
        }

        public void SetLoading(bool isLoading)
        {
            if (loader != null)
            {
                loader.SetActive(isLoading);
            }
        }

        private void OnClicked()
        {
            Clicked?.Invoke(this, _breed);
        }
    }
}
