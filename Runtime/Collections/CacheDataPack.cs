using System;
using UnityEngine;

namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Serialized pool configuration for Cache.
    /// </summary>
    [Serializable]
    public struct CacheDataPack {

        [Range(1, 100)]
        public int startCount;
        [Range(1, 100)]
        public int growCount;
        [Range(0, 1000)]
        public int maxCount;

        public CacheDataPack(int startCount = 10, int growCount = 1, int maxCount = 0) {
            this.startCount = startCount;
            this.growCount = growCount;
            this.maxCount = maxCount;
        }

    }

}