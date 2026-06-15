using System;
using System.Collections.Generic;
using TestTabs.Clicker;
using TestTabs.Core;
using TestTabs.Dogs;
using TestTabs.Weather;
using Zenject;

namespace TestTabs.Tabs
{
    /// <summary>
    /// Управляет выбором активной вкладки и вызывает ее жизненный цикл.
    /// </summary>
    public sealed class TabsPresenter : IInitializable, IDisposable
    {
        private readonly MainTabsView _view;
        private readonly Dictionary<TabId, IActivatableTab> _tabs;
        private TabId _currentTabId;
        private IActivatableTab _currentTab;

        [Inject]
        public TabsPresenter(MainTabsView view, ClickerPresenter clickerPresenter, WeatherPresenter weatherPresenter, BreedsPresenter breedsPresenter)
        {
            _view = view;
            _tabs = new Dictionary<TabId, IActivatableTab>
            {
                { TabId.Clicker, clickerPresenter },
                { TabId.Weather, weatherPresenter },
                { TabId.Dogs, breedsPresenter }
            };
        }

        public void Initialize()
        {
            _view.Initialize();
            _view.TabSelected += OnTabSelected;
            SwitchTo(TabId.Clicker);
        }

        public void Dispose()
        {
            _currentTab?.Exit();
            _currentTab = null;
            _view.TabSelected -= OnTabSelected;
            _view.Dispose();
        }

        private void OnTabSelected(TabId tabId)
        {
            SwitchTo(tabId);
        }

        private void SwitchTo(TabId tabId)
        {
            if (_currentTab != null && _currentTabId == tabId)
            {
                return;
            }

            _currentTab?.Exit();
            _currentTabId = tabId;
            _currentTab = _tabs[tabId];
            _view.Show(tabId);
            _currentTab.Enter();
        }
    }
}
