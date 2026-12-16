using System.Collections.Generic;
using OpusGrade.DailyCarry.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace OpusGrade.DailyCarry.Gui {

    /// <summary>
    /// Arranges child elements horizontally in 3D space.
    /// </summary>
    public class HorizontalLayoutGroup3D : MonoBehaviour {

        [ContextMenu("Rebuild")]
        public void Rebuild() => RebuildInternal(_layoutData, _container);

        public void Rebuild(LayoutData layoutData, Transform container = null) {
            if (!_initialised) _ = InitialiseTask();
            RebuildInternal(layoutData, container);
        }

        #region Internal Fields

        private bool _initialised;
        private LayoutData _layoutData;
        private Transform _container;
        private readonly List<Transform> _children = new();

        private float _minLayoutScale = 0.7f;
        private const float MaxLayoutScale = 1.0f;
        private const float MinScreenRatio = 1.33f;
        private const float MaxScreenRatio = 2.16f;

        #endregion

        #region Internal Methods

        private void RebuildInternal(LayoutData layoutData, Transform container) {
            if (layoutData) _layoutData = layoutData;

            if (!_layoutData) return;

            _minLayoutScale = _layoutData.minScreenRatio;
            _container = container ? container : transform;
            EnsureStackables();

            int count = _container.childCount;

            if (count == 0) return;

            float screenRatio = (float)Screen.height / Screen.width;
            float normalized = Mathf.InverseLerp(MinScreenRatio, MaxScreenRatio, screenRatio);
            float ratioScale = Mathf.Lerp(MaxLayoutScale, _minLayoutScale, normalized);
            float layoutSize = _layoutData.useScreenSize ? _layoutData.layoutSize * ratioScale : _layoutData.layoutSize;

            float total = 0f;
            float[] sizes = new float[count];

            Vector3 direction = Vector3.right;

            // measure
            for (int i = 0; i < count; i++) {
                Transform t = _container.GetChild(Idx(i));
                float size = 0f;

                if (layoutData.useChildSize) {
                    Renderer r = t.GetComponent<Renderer>();
                    if (r) size = Vector3.Dot(r.bounds.size, direction);
                }

                sizes[i] = size;
                total += size;
            }

            float usedSpacing = layoutData.spacing;

            switch (layoutData.mode) {
                case LayoutData.LayoutMode.Fit when count > 1: {
                    float totalWithSpacing = total + layoutData.spacing * (count - 1);

                    if (totalWithSpacing > layoutSize) {
                        // switch to fill
                        float free = layoutSize - total;
                        usedSpacing = free / (count - 1);
                        total = layoutSize;
                    } else {
                        // keep fixed spacing
                        usedSpacing = layoutData.spacing;
                        total = totalWithSpacing;
                    }

                    break;
                }
                case LayoutData.LayoutMode.Fill when count > 1: {
                    float free = layoutSize - total;
                    usedSpacing = free / (count - 1);
                    total = layoutSize;

                    break;
                }
                case LayoutData.LayoutMode.Fixed:
                default: total += layoutData.spacing * (count - 1); break;
            }

            // alignment
            float start = layoutData.align switch {
                LayoutData.Align.Center => -total * 0.5f,
                LayoutData.Align.Left => 0f,
                LayoutData.Align.Right => -total,
                _ => 0f
            };

            float pos = start;

            // place
            for (int i = 0; i < count; i++) {
                Transform t = _container.GetChild(Idx(i));

                pos += sizes[i] * 0.5f;
                t.localPosition = direction * pos;
                pos += sizes[i] * 0.5f;

                if (i < count - 1) pos += usedSpacing;
            }

            return;

            int Idx(int i) => layoutData.reverseArrangement ? count - 1 - i : i;
        }

        private void EnsureStackables() {
            bool isChildListValid = _children.Count == _container.childCount && _children.Contains(null);
            if (!isChildListValid) CollectChildren();
        }

        private void CollectChildren() {
            _children.Clear();

            foreach (Transform child in _container) _children.Add(child);
        }

        private async UniTask InitialiseTask() {
            await DataProvider.InitialiseTask;
            _layoutData = DataProvider.Get<LayoutData>();

            _initialised = true;
        }

        /// <summary>
        /// Called from Start to initialise the script instance.
        /// </summary>
        private void Initialise() => _ = InitialiseTask();

        /// <summary>
        /// Called from Update to handle per-frame logic.
        /// </summary>
        private void Tick() { }

        /// <summary>
        /// Called from OnDestroy to dispose the script instance.
        /// </summary>
        private void Dispose() { }

        /// <summary>
        /// Called before the first frame update
        /// </summary>
        private void Start() => Initialise();

        /// <summary>
        /// Called once per frame (delete if unused).
        /// </summary>
        private void Update() => Tick();

        /// <summary>
        /// Called when the object is destroyed.
        /// </summary>
        private void OnDestroy() => Dispose();

        #endregion

    }

}