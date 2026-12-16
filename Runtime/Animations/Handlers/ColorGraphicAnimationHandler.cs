using System;
using System.Collections;
using OpusGrade.DailyCarry.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles graphic color animations.
    /// </summary>
    public class ColorGraphicAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Color endColor, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            Color startColor = Color.magenta;
            Graphic[] graphics = GetComponentsInChildren<Graphic>();
            if (graphics.Length > 0) startColor = graphics[0].color;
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
            Graphic[] graphics = GetComponentsInChildren<Graphic>();

            for (int i = 0; i < graphics.Length; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = status ? _endColor : _startColor;
            }
        }

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            if (AnimationData.propertyName.IsNullOrEmpty()) return;
            SetToIntro(!status);
            Color targetColor = status ? _endColor : _startColor;
            if (_color != null) StopCoroutine(_color);
            _color = AnimationsLibrary.ColorGraphic(gameObject, targetColor, AnimationData.duration, AnimationData.animationCurve, onEnd, AnimationData.delay);
            StartCoroutine(_color);
        }

        #endregion

    }

}