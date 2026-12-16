using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles graphic fade animations.
    /// </summary>
    public class FadeGraphicAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(float endOpacity = 1f, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            float startOpacity = 0;
            Graphic[] graphics = GetComponentsInChildren<Graphic>();
            if (graphics.Length > 0) startOpacity = graphics[0].color.a;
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
            Graphic[] graphics = GetComponentsInChildren<Graphic>();

            for (int i = 0; i < graphics.Length; i++) {
                if (!graphics[i]) continue;
                Color color = graphics[i].color;
                graphics[i].color = new Color(color.r, color.g, color.b, status ? _endOpacity : _startOpacity);
            }
        }

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            SetToIntro(!status);
            float targetOpacity = status ? _endOpacity : _startOpacity;
            if (_fade != null) StopCoroutine(_fade);
            _fade = AnimationsLibrary.FadeGraphic(transform, targetOpacity, AnimationData.duration, AnimationData.animationCurve, onEnd, AnimationData.delay);
            StartCoroutine(_fade);
        }

        #endregion

    }

}