using System;
using System.Collections;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles scale animations.
    /// </summary>
    public class ScaleAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Vector3? endScale = null, bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null)
            => SetUpAnimation(endScale, transform.localScale, loop, dataId, delay, onEnd);

        public void SetUpAnimation(Vector3? endScale = null, Vector3? startScale = null, bool loop = false, string dataId = "", float delay = 0f,
            Action onEnd = null) {
            _endScale = endScale ?? Vector3.one;
            _startScale = startScale ?? Vector3.zero;

            SetToOutro();

            if (loop)
                StartLoopAnimation(dataId, delay, onEnd);
            else
                IntroAnimation(dataId, delay, onEnd);
        }

        #region Internal Fields

        private Vector3 _endScale = Vector3.one;
        private Vector3 _startScale = Vector3.zero;
        private IEnumerator _scale;

        #endregion

        #region Internal Methods

        protected override void SetToIntro(bool status) => transform.localScale = status ? _endScale : _startScale;

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            SetToIntro(!status);
            Vector3 targetScale = status ? _endScale : _startScale;
            if (_scale != null) StopCoroutine(_scale);
            _scale = AnimationsLibrary.Scale(transform, targetScale, AnimationData.duration, AnimationData.animationCurve, onEnd, AnimationData.delay);
            StartCoroutine(_scale);
        }

        #endregion

    }

}