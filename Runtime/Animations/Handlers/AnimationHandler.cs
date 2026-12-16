using System;
using System.Collections;
using OpusGrade.DailyCarry.Data;
using OpusGrade.DailyCarry.Extensions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace OpusGrade.DailyCarry.Animations.Handlers {

    /// <summary>
    /// Base class for all animation handlers.
    /// </summary>
    public abstract class AnimationHandler : MonoBehaviour {

        private bool _initialised;
        private IEnumerator _animation;
        private IEnumerator _animationLoop;

        protected bool IsLooping;
        protected AnimationData AnimationData;

        [ContextMenu("SetToIntroAnimation")]
        public void SetToIntroAnimation() => _ = SetToIntroAnimationAsync(true);

        public void SetToIntroAnimation(string dataId) => _ = SetToIntroAnimationAsync(true, dataId);

        [ContextMenu("SetToOutroAnimation")]
        public void SetToOutroAnimation() => _ = SetToIntroAnimationAsync(false);

        public void SetToOutroAnimation(string dataId) => _ = SetToIntroAnimationAsync(false, dataId);

        [ContextMenu("IntroAnimation")]
        public void IntroAnimation() => _ = IntroAnimationAsync(true);

        public void IntroAnimation(Action onEnd) => _ = IntroAnimationAsync(true, onEnd: onEnd);

        public void IntroAnimation(float delay, Action onEnd = null) => _ = IntroAnimationAsync(true, delay: delay, onEnd: onEnd);

        public void IntroAnimation(string dataId, float delay = 0f, Action onEnd = null) => _ = IntroAnimationAsync(true, dataId, delay, onEnd);

        [ContextMenu("OutroAnimation")]
        public void OutroAnimation() => _ = IntroAnimationAsync(false);

        public void OutroAnimation(Action onEnd) => _ = IntroAnimationAsync(false, onEnd: onEnd);

        public void OutroAnimation(float delay, Action onEnd = null) => _ = IntroAnimationAsync(false, delay: delay, onEnd: onEnd);

        public void OutroAnimation(string dataId, float delay = 0f, Action onEnd = null) => _ = IntroAnimationAsync(false, dataId, delay, onEnd);

        [ContextMenu("StartLoopAnimation")]
        public void StartLoopAnimation() => _ = StartLoopAnimationAsync();

        public void StartLoopAnimation(Action onEnd) => _ = StartLoopAnimationAsync(onEnd: onEnd);

        public void StartLoopAnimation(float delay, Action onEnd = null) => _ = StartLoopAnimationAsync(delay: delay, onEnd: onEnd);

        public void StartLoopAnimation(string dataId, float delay = 0f, Action onEnd = null) => _ = StartLoopAnimationAsync(dataId, delay, onEnd);

        [ContextMenu("StopLoopAnimation")]
        public void StopLoopAnimation() {
            if (_animationLoop != null) {
                IsLooping = false;
                StopCoroutine(_animationLoop);
            }
        }

        protected virtual void OnEnable() => SetToOutroAnimation();

        /// <summary>
        /// Setter body.
        /// </summary>
        protected void SetToIntro() => SetToIntro(true);

        /// <summary>
        /// Setter body.
        /// </summary>
        protected void SetToOutro() => SetToIntro(false);

        /// <summary>
        /// Animation body.
        /// </summary>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        protected void PlayIntroAnimation(Action onEnd = null) => PlayIntroAnimation(true, onEnd);

        /// <summary>
        /// Setter body.
        /// </summary>
        /// <param name="status">Whether to set to intro or outro.</param>
        protected virtual void SetToIntro(bool status) { }

        /// <summary>
        /// Animation body.
        /// </summary>
        /// <param name="status">Whether the animation should intro or outro.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        protected virtual void PlayIntroAnimation(bool status, Action onEnd = null) { }

        #region Internal Methods

        private async UniTask SetToIntroAnimationAsync(bool status, string dataId = "") {
            if (!_initialised) await InitialiseTask();

            if (!dataId.IsNullOrEmpty()) {
                AnimationData = DataProvider.Get<AnimationData>(dataId);
                _initialised = true;
            }

            SetToIntro(status);
        }

        private async UniTask IntroAnimationAsync(bool status, string dataId = "", float delay = 0f, Action onEnd = null) {
            if (!_initialised) await InitialiseTask();

            if (!dataId.IsNullOrEmpty()) {
                AnimationData = DataProvider.Get<AnimationData>(dataId);
                _initialised = true;
            }

            if (delay > 0) {
                if (_animation != null) StopCoroutine(_animation);
                _animation = PlayIntroAnimationDelayed(status, delay, onEnd);
                StartCoroutine(_animation);
            } else {
                PlayIntroAnimation(status, onEnd);
            }
        }

        private IEnumerator PlayIntroAnimationDelayed(bool status, float delay = 0f, Action onEnd = null) {
            yield return new WaitForSeconds(delay);
            PlayIntroAnimation(status, onEnd);
        }

        private async UniTask StartLoopAnimationAsync(string dataId = "", float delay = 0f, Action onEnd = null) {
            if (!_initialised) await InitialiseTask();

            if (!dataId.IsNullOrEmpty()) {
                AnimationData = DataProvider.Get<AnimationData>(dataId);
                _initialised = true;
            }

            StopLoopAnimation();
            IsLooping = true;
            _animationLoop = LoopAnimation(delay, onEnd);
            StartCoroutine(_animationLoop);
        }

        protected virtual IEnumerator LoopAnimation(float delay = 0f, Action onEnd = null) {
            yield return new WaitForSeconds(delay);

            while (IsLooping) {
                PlayIntroAnimation(true, onEnd);

                yield return new WaitForSeconds(AnimationData.duration);
                PlayIntroAnimation(false, onEnd);

                yield return new WaitForSeconds(AnimationData.duration);
            }
        }

        private async UniTask InitialiseTask() {
            if (_initialised) return;
            await DataProvider.InitialiseTask;
            AnimationData = DataProvider.Get<AnimationData>();
            _initialised = true;
        }

        /// <summary>
        /// Called from Start to initialise the script instance.
        /// </summary>
        private void Initialise() => _ = InitialiseTask();

        /// <summary>
        /// Called before the first frame update
        /// </summary>
        private void Start() => Initialise();

        #endregion

    }

}