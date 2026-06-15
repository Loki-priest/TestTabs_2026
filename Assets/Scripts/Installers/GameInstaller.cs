using TestTabs.Clicker;
using TestTabs.Config;
using TestTabs.Core.Networking;
using TestTabs.Dogs;
using TestTabs.Tabs;
using TestTabs.UI.Popup;
using TestTabs.Vfx;
using TestTabs.Weather;
using UnityEngine;
using Zenject;

namespace TestTabs.Installers
{
    /// <summary>
    /// Регистрирует сценовые объекты, конфиги, сервисы, модели и презентеры в контейнере Zenject.
    /// </summary>
    public sealed class GameInstaller : MonoInstaller
    {
        [Header("Configs")]
        [SerializeField] private ClickerConfig clickerConfig;
        [SerializeField] private WeatherConfig weatherConfig;
        [SerializeField] private DogApiConfig dogApiConfig;


        [Header("Views")]
        [SerializeField] private MainTabsView tabsView;
        [SerializeField] private ClickerView clickerView;
        [SerializeField] private WeatherView weatherView;
        [SerializeField] private BreedsView breedsView;
        [SerializeField] private InfoPopupView infoPopupView;

        [Header("Pools")]
        [SerializeField] private CurrencyFlyVfx currencyFlyPrefab;
        [SerializeField] private RectTransform currencyFlyRoot;
        [SerializeField, Min(0)] private int currencyFlyPreloadCount = 8;
        [SerializeField] private BreedItemView breedItemPrefab;
        [SerializeField] private RectTransform breedItemsRoot;
        [SerializeField, Min(0)] private int breedItemsPreloadCount = 10;

        public override void InstallBindings()
        {
            BindConfigs();
            BindSceneObjects();
            BindNetworking();
            BindClicker();
            BindWeather();
            BindDogs();
            BindTabs();
        }

        private void BindConfigs()
        {
            Container.Bind<ClickerConfig>().FromInstance(clickerConfig).AsSingle();
            Container.Bind<WeatherConfig>().FromInstance(weatherConfig).AsSingle();
            Container.Bind<DogApiConfig>().FromInstance(dogApiConfig).AsSingle();
        }

        private void BindSceneObjects()
        {
            Container.Bind<MainTabsView>().FromInstance(tabsView).AsSingle();
            Container.Bind<ClickerView>().FromInstance(clickerView).AsSingle();
            Container.Bind<WeatherView>().FromInstance(weatherView).AsSingle();
            Container.Bind<BreedsView>().FromInstance(breedsView).AsSingle();
            Container.Bind<InfoPopupView>().FromInstance(infoPopupView).AsSingle();

            Container.Bind<CurrencyFlyVfxPool>()
                .FromInstance(new CurrencyFlyVfxPool(currencyFlyPrefab, currencyFlyRoot, currencyFlyPreloadCount))
                .AsSingle();

            Container.Bind<BreedItemPool>()
                .FromInstance(new BreedItemPool(breedItemPrefab, breedItemsRoot, breedItemsPreloadCount))
                .AsSingle();
        }

        private void BindNetworking()
        {
            Container.BindInterfacesAndSelfTo<RequestQueue>().AsSingle();
        }

        private void BindClicker()
        {
            Container.Bind<ICurrencyModel>().To<CurrencyModel>().AsSingle();
            Container.Bind<IEnergyModel>().To<EnergyModel>().AsSingle();
            Container.Bind<ClickerController>().AsSingle();
            Container.BindInterfacesAndSelfTo<AutoCollector>().AsSingle();
            Container.BindInterfacesAndSelfTo<EnergyRegenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<ClickerPresenter>().AsSingle();
        }

        private void BindWeather()
        {
            Container.Bind<IWeatherService>().To<WeatherService>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherPresenter>().AsSingle();
        }

        private void BindDogs()
        {
            Container.Bind<DogBreedMapper>().AsSingle();
            Container.Bind<IDogBreedsService>().To<DogBreedsService>().AsSingle();
            Container.BindInterfacesAndSelfTo<BreedsPresenter>().AsSingle();
        }

        private void BindTabs()
        {
            Container.BindInterfacesAndSelfTo<TabsPresenter>().AsSingle();
        }
    }
}
