using System;
using System.Collections.Generic;
using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Runtime registry that tracks active elements by ID. Not serialized; cleared on domain reload.
    /// </summary>
    /// <typeparam name="T">The element type to track.</typeparam>
    public abstract class Index<T> : ScriptableObject {

        [NonSerialized]
        public readonly Dictionary<int, T> Elements = new();

        public IReadOnlyCollection<T> Values => Elements.Values;

        public virtual bool IsNullOrEmpty() => Elements == null || Elements.Count == 0;

        public virtual void Add(int id, T element) => Elements.Add(id, element);

        public virtual bool Remove(int id, out T element) => Elements.Remove(id, out element);

        public virtual bool TryGetElement(int id, out T element) => Elements.TryGetValue(id, out element);

        public virtual T GetElement(int id) => Elements.GetValueOrDefault(id);

    }

}