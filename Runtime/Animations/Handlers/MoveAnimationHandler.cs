using System;
using System.Collections;
using OpusGrade.DailyCarry.Enums;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Handles move animations.
    /// </summary>
    public class MoveAnimationHandler : AnimationHandler {

        public void SetUpDynamicAnimation(Vector3 endPosition, Shape loopShape = Shape.Infinity, Sense loopSense = Sense.Clockwise, bool loop = false,
            string dataId = "", float delay = 0f, Action onEnd = null)
            => SetUpAnimation(endPosition, transform.position, loopShape, loopSense, loop, dataId, delay, onEnd);

        public void SetUpAnimation(Vector3 endPosition, Vector3 startPosition, Shape loopShape = Shape.Infinity, Sense loopSense = Sense.Clockwise,
            bool loop = false, string dataId = "", float delay = 0f, Action onEnd = null) {
            _endPosition = endPosition;
            _startPosition = startPosition;
            _loopShape = loopShape;
            _loopSense = loopSense;

            SetToOutro();

            if (loop)
                StartLoopAnimation(dataId, delay, onEnd);
            else
                IntroAnimation(dataId, delay, onEnd);
        }

        #region Internal Fields

        private Vector3 _endPosition;
        private Vector3 _startPosition;
        private Shape _loopShape;
        private Sense _loopSense;
        private IEnumerator _move;

        #endregion

        #region Internal Methods

        protected override void SetToIntro(bool status) => transform.position = status ? _endPosition : _startPosition;

        protected override void PlayIntroAnimation(bool status, Action onEnd = null) {
            SetToIntro(!status);
            Vector3 targetPosition = status ? _endPosition : _startPosition;
            if (_move != null) StopCoroutine(_move);
            _move = AnimationsLibrary.Move(transform, targetPosition, AnimationData.duration, AnimationData.animationCurve, false, onEnd, AnimationData.delay);
            StartCoroutine(_move);
        }

        protected override IEnumerator LoopAnimation(float delay = 0f, Action onEnd = null) {
            Vector3 centre = (_startPosition + _endPosition) * 0.5f;
            Vector3 delta = _endPosition - _startPosition;
            Vector3 half = delta * 0.5f;

            Vector3 abs = new(Mathf.Abs(delta.x), Mathf.Abs(delta.y), Mathf.Abs(delta.z));
            float direction = _loopSense == Sense.Clockwise ? 1f : -1f;
            int majorIndex = abs.x >= abs.y && abs.x >= abs.z ? 0 : abs.y >= abs.z ? 1 : 2;

            int minorIndex = majorIndex switch {
                0 => abs.y >= abs.z ? 1 : 2,
                1 => abs.x >= abs.z ? 0 : 2,
                _ => abs.x >= abs.y ? 0 : 1
            };

            Vector3 majorAxis;
            Vector3 minorAxis;

            float majorRadius;
            float minorRadius;

            switch (majorIndex) {
                case 0:
                    majorAxis = Vector3.right;
                    majorRadius = half.x;

                    break;
                case 1:
                    majorAxis = Vector3.up;
                    majorRadius = half.y;

                    break;
                default:
                    majorAxis = Vector3.forward;
                    majorRadius = half.z;

                    break;
            }

            switch (minorIndex) {
                case 0:
                    minorAxis = Vector3.right;
                    minorRadius = half.x;

                    break;
                case 1:
                    minorAxis = Vector3.up;
                    minorRadius = half.y;

                    break;
                default:
                    minorAxis = Vector3.forward;
                    minorRadius = half.z;

                    break;
            }

            float t = 0f;

            yield return new WaitForSeconds(delay);

            while (IsLooping) {
                switch (_loopShape) {
                    case Shape.Circle: {
                        t += Time.deltaTime / AnimationData.duration;
                        float angle = Mathf.PI + direction * t * Mathf.PI * 2f;
                        transform.position = centre + majorAxis * (Mathf.Cos(angle) * majorRadius) + minorAxis * (Mathf.Sin(angle) * minorRadius);

                        break;
                    }
                    case Shape.Infinity: {
                        t += Time.deltaTime / AnimationData.duration;
                        float angle = Mathf.PI + direction * t * Mathf.PI * 2f;
                        float sin = Mathf.Sin(angle);
                        float cos = Mathf.Cos(angle);
                        transform.position = centre + majorAxis * (sin * majorRadius) + minorAxis * (sin * cos * minorRadius);

                        break;
                    }
                    case Shape.None: break;
                    default: throw new ArgumentOutOfRangeException();
                }

                yield return null;
            }
        }

        #endregion

    }

}