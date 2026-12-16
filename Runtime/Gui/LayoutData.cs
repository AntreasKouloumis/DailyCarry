using UnityEngine;

namespace OpusGrade.DailyCarry.Gui {

    /// <summary>
    /// Defines layout mode, alignment, spacing, and screen-ratio settings.
    /// </summary>
    [CreateAssetMenu(fileName = "LayoutData", menuName = "AntreasKouloumis/Data/Gui/LayoutData")]
    public class LayoutData : ScriptableObject {

        public enum Align {

            Center,
            Left,
            Right,
            Top,
            Bottom

        }

        public enum LayoutMode { Fixed, Fill, Fit }

        [Header("Layout")]
        public LayoutMode mode = LayoutMode.Fit;

        public bool useScreenSize = true;

        [Range(1f, 100f)]
        public float layoutSize = 10f;

        [Range(0.1f, 1f)]
        public float minScreenRatio = 0.7f;

        [Header("Alignment")]
        public Align align = Align.Center;

        public bool reverseArrangement;

        [Header("Spacing")]
        public float spacing = 0.5f;

        public bool useChildSize = true;

    }

}