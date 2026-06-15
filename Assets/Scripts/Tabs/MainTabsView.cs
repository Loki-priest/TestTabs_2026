using System;
using TestTabs.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TestTabs.Tabs
{
    /// <summary>
    /// Отображает нижнюю навигацию и переключает корневые объекты вкладок.
    /// </summary>
    public sealed class MainTabsView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button clickerButton;
        [SerializeField] private Button weatherButton;
        [SerializeField] private Button dogsButton;

        [Header("Tabs")]
        [SerializeField] private GameObject clickerRoot;
        [SerializeField] private GameObject weatherRoot;
        [SerializeField] private GameObject dogsRoot;

        public event Action<TabId> TabSelected;

        public void Initialize()
        {
            clickerButton.onClick.AddListener(() => TabSelected?.Invoke(TabId.Clicker));
            weatherButton.onClick.AddListener(() => TabSelected?.Invoke(TabId.Weather));
            dogsButton.onClick.AddListener(() => TabSelected?.Invoke(TabId.Dogs));
        }

        public void Dispose()
        {
            clickerButton.onClick.RemoveAllListeners();
            weatherButton.onClick.RemoveAllListeners();
            dogsButton.onClick.RemoveAllListeners();
        }

        public void Show(TabId tabId)
        {
            clickerRoot.SetActive(tabId == TabId.Clicker);
            weatherRoot.SetActive(tabId == TabId.Weather);
            dogsRoot.SetActive(tabId == TabId.Dogs);
        }
    }
}
