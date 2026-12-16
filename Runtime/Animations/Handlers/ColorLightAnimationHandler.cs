using System;
using System.Collections;
using OpusGrade.DailyCarry.Extensions;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles light color animations.
    /// </summary>
    public class ColorLightAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Color endColor, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            Color startColor = Color.magenta;
            Light[] lights = GetComponentsInChildren<Light>();
            if (lights.Length > 0) startColor = lights[0].color;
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
            Light[] lights = GetComponentsInChildren<Light>();

            for (int i = 0; i < lights.Length; i++)
                if (lights[i])
                    lights[i].color = status ? _endColor : _startColor;
        }

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            SetToIntro(!status);
            Color targetColor = status ? _endColor : _startColor;
            if (_color != null) StopCoroutine(_color);
            _color = AnimationsLibrary.ColorLight(gameObject, targetColor, AnimationData.duration, AnimationData.animationCurve, onEnd, AnimationData.delay);
            StartCoroutine(_color);
        }

        #endregion

    }

}