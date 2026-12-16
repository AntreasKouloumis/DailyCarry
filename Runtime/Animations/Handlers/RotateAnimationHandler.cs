using System;
using System.Collections;
using OpusGrade.DailyCarry.Enums;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles rotate animations.
    /// </summary>
    public class RotateAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Vector3 endRotation, Shape loopShape = Shape.Infinity, Sense loopSense = Sense.Clockwise, bool loop = false,
            string dataId = "", float delay = 0f, Action onEnd = null)
            => SetUpAnimation(endRotation, transform.localEulerAngles, loopShape, loopSense, loop, dataId, delay, onEnd);

        public void SetUpAnimation(Vector3 endRotation, Vector3 startRotation, Shape loopShape = Shape.Infinity, Sense loopSense = Sense.Clockwise,
            bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            _endRotation = endRotation;
            _startRotation = startRotation;
            _loopShape = loopShape;
            _loopSense = loopSense;

            SetToOutro();

            if (loop)
                StartLoopAnimation(dataId, delay, onEnd);
            else
                IntroAnimation(dataId, delay, onEnd);
        }

        #region Internal Fields

        private Vector3 _endRotation;
        private Vector3 _startRotation;
        private Shape _loopShape;
        private Sense _loopSense;
        private IEnumerator _rotate;

        #endregion

        #region Internal Methods

        protected override void SetToIntro(bool status) => transform.localEulerAngles = status ? _endRotation : _startRotation;

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            SetToIntro(!status);
            Vector3 targetRotation = status ? _endRotation : _startRotation;
            if (_rotate != null) StopCoroutine(_rotate);

            _rotate = AnimationsLibrary.RotateEuler(transform, targetRotation, AnimationData.duration, AnimationData.animationCurve, true, onEnd,
                AnimationData.delay);

            StartCoroutine(_rotate);
        }

        protected override IEnumerator LoopAnimation(float delay = 0f, Action onEnd = null) {
            yield return new WaitForSeconds(delay);

            while (IsLooping) {
                PlayIntroAnimation(true, onEnd);

                yield return new WaitForSeconds(AnimationData.duration);
                PlayIntroAnimation(false, onEnd);

                yield return new WaitForSeconds(AnimationData.duration);
            }
        }

        #endregion

    }

}