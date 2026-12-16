using System;
using System.Collections.Generic;
using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Index with a secondary element dictionary for dual-list tracking.
    /// </summary>
    /// <typeparam name="T">Component type that implements ICacheable.</typeparam>
    public abstract class IndexTuple<T> : Index<T> where T : Component, ICacheable {

        [NonSerialized]
        public readonly Dictionary<int, T> SecondaryElements = new();

        public IReadOnlyCollection<T> SecondaryValues => SecondaryElements.Values;

        public virtual void AddSecondary(int id, T element) => SecondaryElements.Add(id, element);

        public virtual bool RemoveSecondary(int id, out T element) => SecondaryElements.Remove(id, out element);

        public virtual bool TryGetSecondaryElement(int id, out T element) => SecondaryElements.TryGetValue(id, out element);

        public virtual T GetSecondaryElement(int id) => SecondaryElements.GetValueOrDefault(id);

    }

}