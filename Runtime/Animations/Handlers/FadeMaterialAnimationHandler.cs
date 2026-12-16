using System;
using System.Collections;
using OpusGrade.DailyCarry.Extensions;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles material fade animations.
    /// </summary>
    public class FadeMaterialAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(float endOpacity = 1f, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            float startOpacity = 0;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();

            if (renderers.Length > 0 && renderers[0].materials.Length > 0 &&
                renderers[0].materials[0] && renderers[0].materials[0].HasColor(AnimationData.propertyName))
                startOpacity = renderers[0].materials[0].GetColor(AnimationData.propertyName).a;

            SetUpAnimation(endOpacity, startOpacity, loop, dataId, delay, onEnd);
        }

        public void SetUpAnimation(float endOpacity = 1f, float startOpacity = 0f, bool loop = false, string dataId = "", float delay = 0f,
            Action onEnd = null) {
            _endOpacity = endOpacity;
            _startOpacity = startOpacity;

            SetToOutro();

            if (loop)
                StartLoopAnimation(dataId, delay, onEnd);
            else
                IntroAnimation(dataId, delay, onEnd);
        }

        #region Internal Fields

        private float _endOpacity = 1f;
        private float _startOpacity;
        private IEnumerator _fade;

        #endregion

        #region Internal Methods

        protected override void SetToIntro(bool status) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();

            for (int i = 0; i < renderers.Length; i++) {
                if (!renderers[i]) continue;

                for (int j = 0; j < renderers[i].materials.Length; j++) {
                    if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(AnimationData.propertyName)) continue;
                    Color color = renderers[i].materials[j].GetColor(AnimationData.propertyName);

                    renderers[i].materials[j].SetColor(AnimationData.propertyName,
                        new Color(color.r, color.g, color.b, status ? _endOpacity : _startOpacity));
                }
            }
        }

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            SetToIntro(!status);
            float targetOpacity = status ? _endOpacity : _startOpacity;
            if (_fade != null) StopCoroutine(_fade);

            _fade = AnimationsLibrary.FadeMaterial(transform, targetOpacity, AnimationData.duration, AnimationData.animationCurve, AnimationData.propertyName,
                onEnd,
                AnimationData.delay);

            StartCoroutine(_fade);
        }

        #endregion

    }

}