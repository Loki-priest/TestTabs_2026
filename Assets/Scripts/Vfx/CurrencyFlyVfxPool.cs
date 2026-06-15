using System.Collections.Generic;
using UnityEngine;

namespace TestTabs.Vfx
{
    /// <summary>
    /// Переиспользует UI-эффекты полета валюты.
    /// </summary>
    public sealed class CurrencyFlyVfxPool
    {
        private readonly CurrencyFlyVfx _prefab;
        private readonly Transform _root;
        private readonly Stack<CurrencyFlyVfx> _pool = new Stack<CurrencyFlyVfx>();

        public CurrencyFlyVfxPool(CurrencyFlyVfx prefab, Transform root, int preloadCount)
        {
            _prefab = prefab;
            _root = root;

            for (int i = 0; i < preloadCount; i++)
            {
                CurrencyFlyVfx instance = Create();
                Release(instance);
            }
        }

        public void Play(Vector3 startWorldPosition, Vector3 endWorldPosition, string text)
        {
            CurrencyFlyVfx instance = Rent();
            instance.Play(startWorldPosition, endWorldPosition, text, Release);
        }

        private CurrencyFlyVfx Rent()
        {
            if (_pool.Count > 0)
            {
                return _pool.Pop();
            }

            return Create();
        }

        private CurrencyFlyVfx Create()
        {
            CurrencyFlyVfx instance = Object.Instantiate(_prefab, _root);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private void Release(CurrencyFlyVfx instance)
        {
            instance.gameObject.SetActive(false);
            instance.transform.SetParent(_root, false);
            _pool.Push(instance);
        }
    }
}
