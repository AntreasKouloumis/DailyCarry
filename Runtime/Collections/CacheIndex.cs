using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// IndexTuple with serialized pool configuration for use with Cache.
    /// </summary>
    /// <typeparam name="T">Component type that implements ICacheable.</typeparam>
    public abstract class CacheIndex<T> : IndexTuple<T> where T : Component, ICacheable {

        [Header("Fields")]
        public CacheDataPack cacheDataPack = new() {
            startCount = 10,
            growCount = 1,
            maxCount = 0
        };

    }

}