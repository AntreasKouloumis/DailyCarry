#if UNITY_EDITOR
using OpusGrade.DailyCarry.Collections;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Collections {

    /// <summary>
    /// Custom inspector for CacheIndex assets.
    /// </summary>
    public abstract class CacheIndexEditor<T> : IndexTupleEditor<T> where T : Component, ICacheable {

        protected override string PrimaryLabel => "Active";
        protected override string SecondaryLabel => "Cached";

    }

}
#endif
