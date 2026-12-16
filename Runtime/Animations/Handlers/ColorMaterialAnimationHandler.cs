using System;
using System.Collections;
using OpusGrade.DailyCarry.Extensions;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles material color animations.
    /// </summary>
    public class ColorMaterialAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Color endColor, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            Color startColor = Color.magenta;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();

            if (renderers.Length > 0 && renderers[0].materials.Length > 0 &&
                renderers[0].materials[0] && renderers[0].materials[0].HasColor(AnimationData.propertyName))
                startColor = renderers[0].materials[0].GetColor(AnimationData.propertyName);

            SetUpAnimation(endColor, startColor, loop, dataId, delay, onEnd);
        }

        public void SetUpAnimation(Color endColor, Color startColor, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            _endColor = endColor;
            _startColor = startColor;

            SetToOutro();

            if (loop)
                StartLoopAnimation(dataId, delay, onEnd);
            else
                IntroAnimation(dataId, delay, onEnd);
        }

        #region Internal Fields

        private Color _endColor;
        private Color _startColor;
        private IEnumerator _color;

        #endregion

        #region Internal Methods

        protected override void SetToIntro(bool status) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();

            for (int i = 0; i < renderers.Length; i++) {
                if (!renderers[i]) continue;

                for (int j = 0; j < renderers[i].materials.Length; j++) {
                    if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(AnimationData.propertyName)) continue;
                    renderers[i].materials[j].SetColor(AnimationData.propertyName, status ? _endColor : _startColor);
                }
            }
        }

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            SetToIntro(!status);
            if (_color != null) StopCoroutine(_color);

            _color = AnimationsLibrary.ColorMaterial(gameObject, status ? _endColor : _startColor, AnimationData.duration, AnimationData.animationCurve,
                AnimationData.propertyName, onEnd, AnimationData.delay);

            StartCoroutine(_color);
        }

        #endregion

    }

}