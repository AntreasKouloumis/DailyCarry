using System.Collections.Generic;
using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Design-time collection of ScriptableObject data entries with lookup by ID, first, and random.
    /// </summary>
    /// <typeparam name="T">A ScriptableObject type that implements ICatalogable.</typeparam>
    public abstract class Catalog<T> : ScriptableObject where T : ScriptableObject, ICatalogable {

        protected abstract List<T> Items { get; }

        private Dictionary<int, T> _map;

        private void BuildMap() {
            _map = new Dictionary<int, T>(Items.Count);
            foreach (T item in Items) _map[item.CatalogId] = item;
        }

        private void EnsureMap() {
            if (_map == null) BuildMap();
        }

        public T GetFirst() {
            EnsureMap();

            return Items.Count > 0 ? Items[0] : null;
        }

        public T GetRandom() {
            EnsureMap();

            return Items.Count > 0 ? Items[Random.Range(0, Items.Count)] : null;
        }

        public T Get(int id) {
            EnsureMap();
            _map.TryGetValue(id, out T item);

            return item;
        }

    }

}