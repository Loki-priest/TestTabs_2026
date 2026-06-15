using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Core;
using TestTabs.Core.Networking;
using TestTabs.UI.Popup;
using Zenject;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Управляет вкладкой пород собак, загрузкой списка, деталями и popup-окном.
    /// </summary>
    public sealed class BreedsPresenter : IActivatableTab, IDisposable
    {
        private readonly BreedsView _view;
        private readonly IDogBreedsService _dogBreedsService;
        private readonly IRequestQueue _requestQueue;
        private readonly BreedItemPool _itemPool;
        private readonly InfoPopupView _popupView;

        private bool _isActive;
        private CancellationTokenSource _tabCts;
        private CancellationTokenSource _detailsCts;
        private BreedItemView _loadingItem;
        private readonly List<BreedItemView> _visibleItems = new List<BreedItemView>();

        [Inject]
        public BreedsPresenter(
            BreedsView view,
            IDogBreedsService dogBreedsService,
            IRequestQueue requestQueue,
            BreedItemPool itemPool,
            InfoPopupView popupView)
        {
            _view = view;
            _dogBreedsService = dogBreedsService;
            _requestQueue = requestQueue;
            _itemPool = itemPool;
            _popupView = popupView;
        }

        public void Enter()
        {
            _isActive = true;
            _tabCts = new CancellationTokenSource();
            _popupView.Hide();
            LoadBreedsAsync(_tabCts.Token).Forget();
        }

        public void Exit()
        {
            _isActive = false;
            CancelDetailsRequest();
            CancelTabRequests();
            _view.Clear();
            _popupView.Hide();
            ClearDetailLoader();
            UnsubscribeVisibleItems();
            _itemPool.ReleaseAll();
            _visibleItems.Clear();
        }

        public void Dispose()
        {
            CancelDetailsRequest();
            CancelTabRequests();
            UnsubscribeVisibleItems();
        }

        private async UniTaskVoid LoadBreedsAsync(CancellationToken cancellationToken)
        {
            UnsubscribeVisibleItems();
            _itemPool.ReleaseAll();
            _visibleItems.Clear();
            _view.SetError(string.Empty);
            _view.ShowListLoader(true);

            try
            {
                IReadOnlyList<DogBreed> breeds = await _dogBreedsService.GetBreedsAsync(this, cancellationToken);

                if (!_isActive || cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                _view.ShowListLoader(false);
                _view.SetError(string.Empty);

                for (int i = 0; i < breeds.Count; i++)
                {
                    BreedItemView item = _itemPool.Rent();
                    item.SetData(i + 1, breeds[i]);
                    item.Clicked += OnBreedClicked;
                    _visibleItems.Add(item);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (ApiRequestException exception)
            {
                ShowListErrorIfActive($"Dog breeds request failed ({exception.ResponseCode}): {exception.Message}");
            }
            catch (Exception exception)
            {
                ShowListErrorIfActive(exception.Message);
            }
        }

        private void OnBreedClicked(BreedItemView item, DogBreed breed)
        {
            if (!_isActive || _tabCts == null)
            {
                return;
            }

            CancelDetailsRequest();
            _requestQueue.CancelActiveAndRemoveQueuedByKey(DogBreedsService.BreedDetailsRequestKey);
            ClearDetailLoader();

            _loadingItem = item;
            _loadingItem.SetLoading(true);

            _detailsCts = CancellationTokenSource.CreateLinkedTokenSource(_tabCts.Token);
            LoadBreedDetailsAsync(breed.Id, _detailsCts.Token).Forget();
        }

        private async UniTaskVoid LoadBreedDetailsAsync(string breedId, CancellationToken cancellationToken)
        {
            try
            {
                DogBreed breed = await _dogBreedsService.GetBreedByIdAsync(breedId, this, cancellationToken);

                if (!_isActive || cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                ClearDetailLoader();
                _popupView.Show(breed.Name, breed.Description);
            }
            catch (OperationCanceledException)
            {
            }
            catch (ApiRequestException exception)
            {
                ShowListErrorIfActive($"Dog breed request failed ({exception.ResponseCode}): {exception.Message}");
                ClearDetailLoader();
            }
            catch (Exception exception)
            {
                ShowListErrorIfActive(exception.Message);
                ClearDetailLoader();
            }
        }

        private void ShowListErrorIfActive(string error)
        {
            if (!_isActive)
            {
                return;
            }

            _view.ShowListLoader(false);
            _view.SetError(error);
        }

        private void ClearDetailLoader()
        {
            if (_loadingItem != null)
            {
                _loadingItem.SetLoading(false);
                _loadingItem = null;
            }
        }

        private void CancelTabRequests()
        {
            if (_tabCts != null)
            {
                _tabCts.Cancel();
                _tabCts.Dispose();
                _tabCts = null;
            }

            _requestQueue.CancelActiveAndRemoveQueuedByOwner(this);
        }

        private void CancelDetailsRequest()
        {
            if (_detailsCts == null)
            {
                return;
            }

            _detailsCts.Cancel();
            _detailsCts.Dispose();
            _detailsCts = null;
        }

        private void UnsubscribeVisibleItems()
        {
            foreach (BreedItemView item in _visibleItems)
            {
                item.Clicked -= OnBreedClicked;
            }
        }
    }
}
