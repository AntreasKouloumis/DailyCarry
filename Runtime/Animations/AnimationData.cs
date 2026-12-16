using UnityEngine;

namespace OpusGrade.DailyCarry.Animations {

    /// <summary>
    /// Defines a single animation's delay, duration, easing curve, and target property.
    /// </summary>
    [CreateAssetMenu(fileName = "AnimationData", menuName = "AntreasKouloumis/Data/Animations/AnimationData")]
    public class AnimationData : ScriptableObject {

        [Header("Fields")]
        [Range(0f, 10f)]
        public float delay;

        [Range(0f, 100f)]
        public float duration = 1;

        public AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        public string propertyName = "_BaseColor";

    }

}