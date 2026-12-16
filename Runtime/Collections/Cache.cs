using System.Collections.Generic;
using OpusGrade.DailyCarry.Extensions;
using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Runtime object pool that manages active and cached elements.
    /// </summary>
    /// <typeparam name="T">Component type that implements ICacheable.</typeparam>
    public class Cache<T> where T : Component, ICacheable {

        private readonly GameObject _prefab;
        private readonly Transform _container;
        private readonly int _growCount = 1;

        private int _nextCachedId;
        private const string ContainerName = "Cache (_)";

        public CacheIndex<T> CacheIndex { get; }

        private readonly Dictionary<int, T> _active;
        private readonly Dictionary<int, T> _cached;
        private readonly CacheDataPack _dataPack;

        public int ActiveCount => _active.Count;
        public int CachedCount => _cached.Count;
        public int TotalCount => ActiveCount + CachedCount;

        public Cache(GameObject prefab, Transform parent, CacheIndex<T> data = null, CacheDataPack dataPack = default) {
            CacheIndex = data;
            _prefab = prefab;

            if (data) {
                _active = data.Elements;
                _cached = data.SecondaryElements;
                _dataPack = data.cacheDataPack;
            } else {
                _active = new Dictionary<int, T>();
                _cached = new Dictionary<int, T>();
                _dataPack = dataPack;
            }

            _container = parent.InstantiateEmpty(ContainerName.ReplaceWith(typeof(T).Name));
            _container.gameObject.SetActive(false);

            Expand(_dataPack.startCount);
        }

        public T Fetch(int id) {
            if (_cached.Count == 0) Expand(_growCount);

            if (_cached.Count == 0) return null;

            int cachedKey = 0;

            foreach (int key in _cached.Keys) {
                cachedKey = key;

                break;
            }

            if (CacheIndex) {
                CacheIndex.RemoveSecondary(cachedKey, out T item);
                CacheIndex.Add(id, item);

                item.gameObject.SetActive(true);
                item.transform.SetParent(_container.parent, false);
                item.transform.localPosition = Vector3.zero;
                item.OnFetch();

                return item;
            } else {
                _cached.Remove(cachedKey, out T item);
                _active.Add(id, item);

                item.gameObject.SetActive(true);
                item.transform.SetParent(_container.parent, false);
                item.transform.localPosition = Vector3.zero;
                item.OnFetch();

                return item;
            }
        }

        public void Stash(int id) {
            if (CacheIndex) {
                if (!CacheIndex.Remove(id, out T item)) return;

                item.OnStash();
                item.gameObject.SetActive(false);
                item.transform.SetParent(_container, false);

                CacheIndex.AddSecondary(_nextCachedId++, item);
            } else {
                if (!_active.Remove(id, out T item)) return;

                item.OnStash();
                item.gameObject.SetActive(false);
                item.transform.SetParent(_container, false);

                _cached.Add(_nextCachedId++, item);
            }
        }

        public void StashAll() {
            List<int> keys = new(_active.Keys);
            foreach (int id in keys) Stash(id);
        }

        public bool TryFind(System.Predicate<T> predicate, out T item) {
            foreach (T element in _active.Values) {
                if (!predicate(element)) continue;
                item = element;

                return true;
            }

            foreach (T element in _cached.Values) {
                if (!predicate(element)) continue;
                item = element;

                return true;
            }

            item = default;

            return false;
        }

        public bool Remove(T item) {
            if (!item) return false;

            foreach (KeyValuePair<int, T> pair in _active) {
                if (pair.Value != item) continue;

                if (CacheIndex)
                    CacheIndex.Remove(pair.Key, out _);
                else
                    _active.Remove(pair.Key, out _);

                return true;
            }

            foreach (KeyValuePair<int, T> pair in _cached) {
                if (pair.Value != item) continue;

                if (CacheIndex)
                    CacheIndex.RemoveSecondary(pair.Key, out _);
                else
                    _cached.Remove(pair.Key, out _);

                return true;
            }

            return false;
        }

        public void Dispose() {
            StashAll();

            List<int> keys = new(_cached.Keys);

            foreach (int id in keys)
                if (CacheIndex) {
                    if (CacheIndex.RemoveSecondary(id, out T item)) Object.Destroy(item.gameObject);
                } else {
                    if (_cached.Remove(id, out T item)) Object.Destroy(item.gameObject);
                }

            if (_container) Object.Destroy(_container.gameObject);
        }

        private void Expand(int count) {
            for (int i = 0; i < count; i++) {
                if (_dataPack.maxCount > 0 && TotalCount >= _dataPack.maxCount) return;

                GameObject go = Object.Instantiate(_prefab, _container);
                go.SetActive(false);

                T item = go.GetComponent<T>();
                if (!item) item = go.AddComponent<T>();

                if (CacheIndex)
                    CacheIndex.AddSecondary(_nextCachedId++, item);
                else
                    _cached.Add(_nextCachedId++, item);
            }
        }

    }

}