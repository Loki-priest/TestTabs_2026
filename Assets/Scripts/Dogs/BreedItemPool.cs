using System.Collections.Generic;
using UnityEngine;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Переиспользует элементы списка пород и управляет активными строками UI.
    /// </summary>
    public sealed class BreedItemPool
    {
        private readonly BreedItemView _prefab;
        private readonly Transform _root;
        private readonly Stack<BreedItemView> _pool = new Stack<BreedItemView>();
        private readonly List<BreedItemView> _activeItems = new List<BreedItemView>();

        public BreedItemPool(BreedItemView prefab, Transform root, int preloadCount)
        {
            _prefab = prefab;
            _root = root;

            for (int i = 0; i < preloadCount; i++)
            {
                BreedItemView item = Create();
                Release(item);
            }
        }

        public BreedItemView Rent()
        {
            BreedItemView item = _pool.Count > 0 ? _pool.Pop() : Create();
            item.transform.SetParent(_root, false);
            item.transform.SetAsLastSibling();
            item.gameObject.SetActive(true);
            _activeItems.Add(item);
            return item;
        }

        public void ReleaseAll()
        {
            for (int i = _activeItems.Count - 1; i >= 0; i--)
            {
                Release(_activeItems[i]);
            }

            _activeItems.Clear();
        }

        private BreedItemView Create()
        {
            BreedItemView item = Object.Instantiate(_prefab, _root);
            item.Initialize();
            item.gameObject.SetActive(false);
            return item;
        }

        private void Release(BreedItemView item)
        {
            item.SetLoading(false);
            item.gameObject.SetActive(false);
            item.transform.SetParent(_root, false);
            _pool.Push(item);
        }
    }
}
