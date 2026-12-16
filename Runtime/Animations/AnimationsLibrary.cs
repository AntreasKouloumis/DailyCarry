using System;
using System.Collections;
using System.Collections.Generic;
using OpusGrade.DailyCarry.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OpusGrade.DailyCarry.Animations {

    /// <summary>
    /// Static utility methods for linear interpolation animations.
    /// </summary>
    public static class AnimationsLibrary {

        #region Position

        /// <summary>
        /// Moves a gameObject with a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to move.</param>
        /// <param name="targetValue">Target position of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator Move(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localPosition = frameValue;
                    else
                        transform.position = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a gameObject with a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to move.</param>
        /// <param name="movingTarget">Moving target to move gameObject towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveLive(GameObject gameObject, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform || !movingTarget) yield break;
                    Vector3 frameTargetValue = movingTarget.position;

                    Vector3 frameValue = Vector3.Lerp(initialValue, frameTargetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localPosition = frameValue;
                    else
                        transform.position = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform || !movingTarget) yield break;
            Vector3 targetValue = movingTarget.position;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to move.</param>
        /// <param name="targetValue">Target position of the transform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator Move(Transform transform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localPosition = frameValue;
                    else
                        transform.position = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to move.</param>
        /// <param name="movingTarget">Moving target to move transform towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveLive(Transform transform, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform || !movingTarget) yield break;
                    Vector3 frameTargetValue = movingTarget.position;

                    Vector3 frameValue = Vector3.Lerp(initialValue, frameTargetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localPosition = frameValue;
                    else
                        transform.position = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform || !movingTarget) yield break;
            Vector3 targetValue = movingTarget.position;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a gameObject with a transform forming an arch using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to move.</param>
        /// <param name="targetValue">Target position of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="archFactor">Scale of the arch.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveArched(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, float archFactor = 1.0f, bool local = true, Action onEnd = null,
            float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            AnimationCurve arch = new(
                new Keyframe(0.0f, 0.0f, 0, 4.5f),
                new Keyframe(0.5f, 1.0f),
                new Keyframe(1.0f, 0.0f, -4.5f, 0));

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    Vector3 archedFrameValue = new(frameValue.x,
                        frameValue.y + arch.Evaluate(elapsedTime / duration) * archFactor, frameValue.z);

                    if (local)
                        transform.localPosition = archedFrameValue;
                    else
                        transform.position = archedFrameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a transform forming an arch using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to move.</param>
        /// <param name="targetValue">Target position of the transform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="archFactor">Scale of the arch.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveArched(Transform transform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, float archFactor = 1.0f, bool local = true, Action onEnd = null,
            float delay = 0f, Action onStart = null) {
            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localPosition : transform.position;
            float elapsedTime = 0;

            AnimationCurve arch = new(
                new Keyframe(0.0f, 0.0f, 0, 4.5f),
                new Keyframe(0.5f, 1.0f),
                new Keyframe(1.0f, 0.0f, -4.5f, 0));

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    Vector3 archedFrameValue = new(frameValue.x,
                        frameValue.y + arch.Evaluate(elapsedTime / duration) * archFactor, frameValue.z);

                    if (local)
                        transform.localPosition = archedFrameValue;
                    else
                        transform.position = archedFrameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localPosition = targetValue;
            else
                transform.position = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a gameObject with a rectTransform using the Vector2.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to move</param>
        /// <param name="targetValue">Target position of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveRect(GameObject gameObject, Vector2 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector2 initialValue = rectTransform.anchoredPosition;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    rectTransform.anchoredPosition = Vector2.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;
            rectTransform.anchoredPosition = targetValue;
            onEnd?.Invoke();
        }

        /// <summary>
        /// Moves a rectTransform using the Vector2.Lerp method.
        /// </summary>
        /// <param name="rectTransform">RectTransform to move</param>
        /// <param name="targetValue">Target position of the rectTransform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator MoveRect(RectTransform rectTransform, Vector2 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector2 initialValue = rectTransform.anchoredPosition;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    rectTransform.anchoredPosition = Vector2.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;
            rectTransform.anchoredPosition = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region Rotation

        /// <summary>
        /// Rotates a gameObject using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to rotate.</param>
        /// <param name="targetValue">Target rotation of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateEuler(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localEulerAngles : transform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localEulerAngles = frameValue;
                    else
                        transform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localEulerAngles = targetValue;
            else
                transform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a gameObject towards a moving target using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to rotate.</param>
        /// <param name="movingTarget">Moving target to rotate gameObject towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateEulerLive(GameObject gameObject, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localEulerAngles : transform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform || !movingTarget) yield break;
                    Vector3 frameTargetValue = movingTarget.position - transform.position;

                    Vector3 frameValue = Vector3.Lerp(initialValue, frameTargetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localEulerAngles = frameValue;
                    else
                        transform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform || !movingTarget) yield break;
            Vector3 targetValue = movingTarget.position - transform.position;

            if (local)
                transform.localEulerAngles = targetValue;
            else
                transform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a gameObject using the Quaternion.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to rotate.</param>
        /// <param name="targetValue">Target rotation of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateQuaternion(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Quaternion initialValue = local ? transform.localRotation : transform.rotation;
            Quaternion quaternionTargetValue = Quaternion.Euler(targetValue);
            float elapsedTime = 0;

            while (elapsedTime < duration) {
                if (!transform) yield break;

                Quaternion frameValue = Quaternion.Lerp(initialValue, quaternionTargetValue,
                    animationCurve.Evaluate(elapsedTime / duration));

                if (local)
                    transform.localRotation = frameValue;
                else
                    transform.rotation = frameValue;

                elapsedTime += Time.deltaTime;

                yield return null;
            }

            if (!transform) yield break;

            if (local)
                transform.localRotation = quaternionTargetValue;
            else
                transform.rotation = quaternionTargetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a gameObject towards a moving target using the Quaternion.LookRotation method.
        /// </summary>
        /// <param name="gameObject">GameObject to rotate.</param>
        /// <param name="movingTarget">Moving target to rotate gameObject towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateQuaternionLive(GameObject gameObject, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float elapsedTime = 0f;
            Quaternion initialValue = local ? transform.localRotation : transform.rotation;

            while (elapsedTime < duration) {
                if (!transform || !movingTarget) yield break;

                Quaternion frameTargetValue = Quaternion.LookRotation(
                    movingTarget.position - transform.position, Vector3.up);

                Quaternion frameValue = Quaternion.Lerp(initialValue, frameTargetValue,
                    animationCurve.Evaluate(elapsedTime / duration));

                if (local)
                    transform.localRotation = frameValue;
                else
                    transform.rotation = frameValue;

                elapsedTime += Time.deltaTime;

                yield return null;
            }

            if (!transform || !movingTarget) yield break;

            Quaternion targetValue = Quaternion.LookRotation(
                movingTarget.position - transform.position, Vector3.up);

            if (local)
                transform.localRotation = targetValue;
            else
                transform.rotation = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to rotate.</param>
        /// <param name="targetValue">Target rotation of the transform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateEuler(Transform transform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localEulerAngles : transform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localEulerAngles = frameValue;
                    else
                        transform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;

            if (local)
                transform.localEulerAngles = targetValue;
            else
                transform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a transform towards a moving target using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to rotate.</param>
        /// <param name="movingTarget">Moving target to rotate transform towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateEulerLive(Transform transform, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? transform.localEulerAngles : transform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform || !movingTarget) yield break;
                    Vector3 frameTargetValue = movingTarget.position - transform.position;

                    Vector3 frameValue = Vector3.Lerp(initialValue, frameTargetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        transform.localEulerAngles = frameValue;
                    else
                        transform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform || !movingTarget) yield break;
            Vector3 targetValue = movingTarget.position - transform.position;

            if (local)
                transform.localEulerAngles = targetValue;
            else
                transform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a transform using the Quaternion.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to rotate.</param>
        /// <param name="targetValue">Target rotation of the transform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateQuaternion(Transform transform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Quaternion initialValue = local ? transform.localRotation : transform.rotation;
            Quaternion quaternionTargetValue = Quaternion.Euler(targetValue);
            float elapsedTime = 0;

            while (elapsedTime < duration) {
                if (!transform) yield break;

                Quaternion frameValue = Quaternion.Lerp(initialValue, quaternionTargetValue,
                    animationCurve.Evaluate(elapsedTime / duration));

                if (local)
                    transform.localRotation = frameValue;
                else
                    transform.rotation = frameValue;

                elapsedTime += Time.deltaTime;

                yield return null;
            }

            if (!transform) yield break;

            if (local)
                transform.localRotation = quaternionTargetValue;
            else
                transform.rotation = quaternionTargetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a transform towards a moving target using the Quaternion.LookRotation method.
        /// </summary>
        /// <param name="transform">Transform to rotate.</param>
        /// <param name="movingTarget">Moving target to rotate transform towards.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateQuaternionLive(Transform transform, Transform movingTarget, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform || !movingTarget) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float elapsedTime = 0f;
            Quaternion initialValue = local ? transform.localRotation : transform.rotation;

            while (elapsedTime < duration) {
                if (!transform || !movingTarget) yield break;

                Quaternion frameTargetValue = Quaternion.LookRotation(
                    movingTarget.position - transform.position, Vector3.up);

                Quaternion frameValue = Quaternion.Lerp(initialValue, frameTargetValue,
                    animationCurve.Evaluate(elapsedTime / duration));

                if (local)
                    transform.localRotation = frameValue;
                else
                    transform.rotation = frameValue;

                elapsedTime += Time.deltaTime;

                yield return null;
            }

            if (!transform || !movingTarget) yield break;

            Quaternion targetValue = Quaternion.LookRotation(
                movingTarget.position - transform.position, Vector3.up);

            if (local)
                transform.localRotation = targetValue;
            else
                transform.rotation = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a gameObject with a rectTransform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to rotate.</param>
        /// <param name="targetValue">Target rotation of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateRect(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? rectTransform.localEulerAngles : rectTransform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        rectTransform.localEulerAngles = frameValue;
                    else
                        rectTransform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;

            if (local)
                rectTransform.localEulerAngles = targetValue;
            else
                rectTransform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        /// <summary>
        /// Rotates a rectTransform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="rectTransform">RectTransform to rotate.</param>
        /// <param name="targetValue">Target rotation of the rectTransform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="local">Whether to alter the local or world value.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator RotateRect(RectTransform rectTransform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, bool local = true, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = local ? rectTransform.localEulerAngles : rectTransform.eulerAngles;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    Vector3 frameValue = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    if (local)
                        rectTransform.localEulerAngles = frameValue;
                    else
                        rectTransform.eulerAngles = frameValue;

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;

            if (local)
                rectTransform.localEulerAngles = targetValue;
            else
                rectTransform.eulerAngles = targetValue;

            onEnd?.Invoke();
        }

        #endregion

        #region Scale

        /// <summary>
        /// Scales a gameObject using the Vector3.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to scale.</param>
        /// <param name="targetValue">Target scale of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator Scale(GameObject gameObject, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            Transform transform = gameObject.transform;

            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = transform.localScale;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    transform.localScale = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;
            transform.localScale = targetValue;
            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales a transform using the Vector3.Lerp method.
        /// </summary>
        /// <param name="transform">Transform to scale.</param>
        /// <param name="targetValue">Target scale of the transform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator Scale(Transform transform, Vector3 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!transform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector3 initialValue = transform.localScale;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!transform) yield break;

                    transform.localScale = Vector3.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!transform) yield break;
            transform.localScale = targetValue;
            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales a gameObject with a rectTransform using the Vector2.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject to scale.</param>
        /// <param name="targetValue">Target scale of the gameObject.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleRect(GameObject gameObject, Vector2 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector2 initialValue = rectTransform.sizeDelta;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    rectTransform.sizeDelta = Vector2.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;
            rectTransform.sizeDelta = targetValue;
            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales a rectTransform using the Vector2.Lerp method.
        /// </summary>
        /// <param name="rectTransform">RectTransform to scale.</param>
        /// <param name="targetValue">Target scale of the rectTransform.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleRect(RectTransform rectTransform, Vector2 targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!rectTransform) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Vector2 initialValue = rectTransform.sizeDelta;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!rectTransform) yield break;

                    rectTransform.sizeDelta = Vector2.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!rectTransform) yield break;
            rectTransform.sizeDelta = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region Transparency

        /// <summary>
        /// Fades all Graphics on a gameObject using the Color.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Graphics to fade.</param>
        /// <param name="targetValue">Target transparency of the Graphics.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeGraphic(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<Graphic> graphics = gameObject.GetAllComponents<Graphic>();

            if (graphics.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < graphics.Count; i++) initialValues.Add(graphics[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < graphics.Count; i++) {
                        if (!graphics[i]) continue;

                        graphics[i].color = Color.Lerp(initialValues[i],
                            new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue),
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < graphics.Count; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades all Graphics on a transform using the Color.Lerp method.
        /// </summary>
        /// <param name="transform">Transform with Graphics to fade.</param>
        /// <param name="targetValue">Target transparency of the Graphics.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeGraphic(Transform transform, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!transform) yield break;
            List<Graphic> graphics = transform.GetAllComponents<Graphic>();

            if (graphics.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < graphics.Count; i++) initialValues.Add(graphics[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < graphics.Count; i++) {
                        if (!graphics[i]) continue;

                        graphics[i].color = Color.Lerp(initialValues[i],
                            new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue),
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < graphics.Count; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades a list of Graphics using the Color.Lerp method.
        /// </summary>
        /// <param name="graphics">List of Graphics to fade.</param>
        /// <param name="targetValue">Target transparency of the Graphics.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeGraphic(List<Graphic> graphics, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (graphics.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < graphics.Count; i++) initialValues.Add(graphics[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < graphics.Count; i++) {
                        if (!graphics[i]) continue;

                        graphics[i].color = Color.Lerp(initialValues[i],
                            new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue),
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < graphics.Count; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades a Graphic using the Color.Lerp method.
        /// </summary>
        /// <param name="graphic">Graphic to fade.</param>
        /// <param name="targetValue">Target transparency of the Graphic.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeGraphic(Graphic graphic, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!graphic) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Color initialValue = graphic.color;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!graphic) yield break;

                    graphic.color = Color.Lerp(initialValue,
                        new Color(initialValue.r, initialValue.g, initialValue.b, targetValue),
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!graphic) yield break;
            graphic.color = new Color(initialValue.r, initialValue.g, initialValue.b, targetValue);
            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades all Materials on a gameObject using the Color.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Materials to fade.</param>
        /// <param name="targetValue">Target transparency of the Materials.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeMaterial(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            List<Renderer> renderers = gameObject.GetAllComponents<Renderer>();

            if (renderers.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<List<Color>> initialValues = new();

            for (int i = 0; i < renderers.Count; i++) {
                List<Color> initialValue = new();

                for (int j = 0; j < renderers[i].materials.Length; j++)
                    initialValue.Add(renderers[i].materials[j].HasColor(propertyName) ? renderers[i].materials[j].GetColor(propertyName) : Color.black);

                initialValues.Add(initialValue);
            }

            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < renderers.Count; i++) {
                        if (!renderers[i]) continue;

                        for (int j = 0; j < renderers[i].materials.Length; j++) {
                            if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(propertyName)) continue;

                            renderers[i].materials[j].SetColor(propertyName, Color.Lerp(initialValues[i][j],
                                new Color(initialValues[i][j].r, initialValues[i][j].g, initialValues[i][j].b, targetValue),
                                animationCurve.Evaluate(elapsedTime / duration)));
                        }
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < renderers.Count; i++) {
                if (!renderers[i]) continue;

                for (int j = 0; j < renderers[i].materials.Length; j++) {
                    if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(propertyName)) continue;

                    renderers[i].materials[j].SetColor(propertyName,
                        new Color(initialValues[i][j].r, initialValues[i][j].g, initialValues[i][j].b, targetValue));
                }
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades all Materials on a transform using the Color.Lerp method.
        /// </summary>
        /// <param name="transform">Transform with Materials to fade.</param>
        /// <param name="targetValue">Target transparency of the Materials.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeMaterial(Transform transform, float targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!transform) yield break;
            List<Renderer> renderers = transform.GetAllComponents<Renderer>();

            if (renderers.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<List<Color>> initialValues = new();

            for (int i = 0; i < renderers.Count; i++) {
                List<Color> initialValue = new();

                for (int j = 0; j < renderers[i].materials.Length; j++)
                    initialValue.Add(renderers[i].materials[j].HasColor(propertyName) ? renderers[i].materials[j].GetColor(propertyName) : Color.black);

                initialValues.Add(initialValue);
            }

            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < renderers.Count; i++) {
                        if (!renderers[i]) continue;

                        for (int j = 0; j < renderers[i].materials.Length; j++) {
                            if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(propertyName)) continue;

                            renderers[i].materials[j].SetColor(propertyName, Color.Lerp(initialValues[i][j],
                                new Color(initialValues[i][j].r, initialValues[i][j].g, initialValues[i][j].b, targetValue),
                                animationCurve.Evaluate(elapsedTime / duration)));
                        }
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < renderers.Count; i++) {
                if (!renderers[i]) continue;

                for (int j = 0; j < renderers[i].materials.Length; j++) {
                    if (!renderers[i].materials[j] || !renderers[i].materials[j].HasColor(propertyName)) continue;

                    renderers[i].materials[j].SetColor(propertyName,
                        new Color(initialValues[i][j].r, initialValues[i][j].g, initialValues[i][j].b, targetValue));
                }
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades a list of Materials using the Color.Lerp method.
        /// </summary>
        /// <param name="materials">List of Materials to fade.</param>
        /// <param name="targetValue">Target transparency of the Materials.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeMaterial(List<Material> materials, float targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (materials.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();

            for (int i = 0; i < materials.Count; i++)
                initialValues.Add(materials[i].HasColor(propertyName) ? materials[i].GetColor(propertyName) : Color.black);

            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < materials.Count; i++) {
                        if (!materials[i] || !materials[i].HasColor(propertyName)) continue;

                        materials[i].SetColor(propertyName, Color.Lerp(initialValues[i],
                            new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue),
                            animationCurve.Evaluate(elapsedTime / duration)));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < materials.Count; i++) {
                if (!materials[i] || !materials[i].HasColor(propertyName)) continue;

                materials[i].SetColor(propertyName,
                    new Color(initialValues[i].r, initialValues[i].g, initialValues[i].b, targetValue));
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fades a Material using the Color.Lerp method.
        /// </summary>
        /// <param name="material">Material to fade.</param>
        /// <param name="targetValue">Target transparency of the Material.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FadeMaterial(Material material, float targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!material) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Color initialValue = material.GetColor(propertyName);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!material) yield break;

                    material.SetColor(propertyName, Color.Lerp(initialValue,
                        new Color(initialValue.r, initialValue.g, initialValue.b, targetValue),
                        animationCurve.Evaluate(elapsedTime / duration)));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!material) yield break;

            material.SetColor(propertyName,
                new Color(initialValue.r, initialValue.g, initialValue.b, targetValue));

            onEnd?.Invoke();
        }

        #endregion

        #region Color

        /// <summary>
        /// Colors all Graphics on a UI gameObject using the Color.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Graphics to color.</param>
        /// <param name="targetValue">Target color of the Graphics.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorGraphic(GameObject gameObject, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<Graphic> graphics = gameObject.GetAllComponents<Graphic>();

            if (graphics.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < graphics.Count; i++) initialValues.Add(graphics[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < graphics.Count; i++) {
                        if (!graphics[i]) continue;

                        graphics[i].color = Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < graphics.Count; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a list of Graphics using the Color.Lerp method.
        /// </summary>
        /// <param name="graphics">List of Graphics to color.</param>
        /// <param name="targetValue">Target color of the Graphics.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorGraphic(List<Graphic> graphics, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (graphics.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < graphics.Count; i++) initialValues.Add(graphics[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < graphics.Count; i++) {
                        if (!graphics[i]) continue;

                        graphics[i].color = Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < graphics.Count; i++) {
                if (!graphics[i]) continue;
                graphics[i].color = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a Graphic using the Color.Lerp method.
        /// </summary>
        /// <param name="graphic">Graphic to color.</param>
        /// <param name="targetValue">Target color of the Graphic.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorGraphic(Graphic graphic, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!graphic) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Color initialValue = graphic.color;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!graphic) yield break;

                    graphic.color = Color.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!graphic) yield break;
            graphic.color = targetValue;
            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors all Materials on a gameObject using the Color.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Materials to color.</param>
        /// <param name="targetValue">Target color of the Materials.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorMaterial(GameObject gameObject, Color targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            List<Renderer> renderers = gameObject.GetAllComponents<Renderer>();

            if (renderers.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < renderers.Count; i++) initialValues.Add(renderers[i].material.GetColor(propertyName));
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < renderers.Count; i++) {
                        if (!renderers[i]) continue;

                        renderers[i].material.SetColor(propertyName, Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration)));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < renderers.Count; i++) {
                if (!renderers[i]) continue;
                renderers[i].material.SetColor(propertyName, targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a list of Materials using the Color.Lerp method.
        /// </summary>
        /// <param name="materials">List of Materials to color.</param>
        /// <param name="targetValue">Target color of the Materials.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorMaterial(List<Material> materials, Color targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (materials.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < materials.Count; i++) initialValues.Add(materials[i].GetColor(propertyName));
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < materials.Count; i++) {
                        if (!materials[i]) continue;

                        materials[i].SetColor(propertyName, Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration)));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < materials.Count; i++) {
                if (!materials[i]) continue;
                materials[i].SetColor(propertyName, targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a Material using the Color.Lerp method.
        /// </summary>
        /// <param name="material">Material to color.</param>
        /// <param name="targetValue">Target color of the Material.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="propertyName">The property name of the color to be edited.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorMaterial(Material material, Color targetValue, float duration,
            AnimationCurve animationCurve, string propertyName, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!material) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Color initialValue = material.GetColor(propertyName);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!material) yield break;

                    material.SetColor(propertyName, Color.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration)));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!material) yield break;
            material.SetColor(propertyName, targetValue);
            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors all Lights on a gameObject using the Color.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Lights to color.</param>
        /// <param name="targetValue">Target color of the Lights.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorLight(GameObject gameObject, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<Light> lights = gameObject.GetAllComponents<Light>(gameObject);

            if (lights.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < lights.Count; i++) initialValues.Add(lights[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < lights.Count; i++) {
                        if (!lights[i]) continue;

                        lights[i].color = Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < lights.Count; i++) {
                if (!lights[i]) continue;
                lights[i].color = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a list of Lights using the Color.Lerp method.
        /// </summary>
        /// <param name="lights">List of Lights to color.</param>
        /// <param name="targetValue">Target color of the Lights.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorLight(List<Light> lights, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (lights.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<Color> initialValues = new();
            for (int i = 0; i < lights.Count; i++) initialValues.Add(lights[i].color);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < lights.Count; i++) {
                        if (!lights[i]) continue;

                        lights[i].color = Color.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < lights.Count; i++) {
                if (!lights[i]) continue;
                lights[i].color = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Colors a Light using the Color.Lerp method.
        /// </summary>
        /// <param name="light">Light to be colored.</param>
        /// <param name="targetValue">Target color of the Light.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ColorLight(Light light, Color targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!light) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            Color initialValue = light.color;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!light) yield break;

                    light.color = Color.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!light) yield break;
            light.color = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region Image

        /// <summary>
        /// Fills the fill of all Images on a gameObject using the Mathf.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Images to fill.</param>
        /// <param name="targetValue">Target fill of the Images.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FillImage(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<Image> images = gameObject.GetAllComponents<Image>(gameObject);

            if (images.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < images.Count; i++) initialValues.Add(images[i].fillAmount);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < images.Count; i++) {
                        if (!images[i]) continue;

                        images[i].fillAmount = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < images.Count; i++) {
                if (!images[i]) continue;
                images[i].fillAmount = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fills the fill of a list of Images using the Mathf.Lerp method.
        /// </summary>
        /// <param name="images">List of Images whose fill to fill.</param>
        /// <param name="targetValue">Target fill of the Images.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FillImage(List<Image> images, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (images.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < images.Count; i++) initialValues.Add(images[i].fillAmount);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < images.Count; i++) {
                        if (!images[i]) continue;

                        images[i].fillAmount = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < images.Count; i++) {
                if (!images[i]) continue;
                images[i].fillAmount = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Fills the fill of an Image using the Mathf.Lerp method.
        /// </summary>
        /// <param name="image">Image whose fill to fill.</param>
        /// <param name="targetValue">Target fill of the Image.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator FillImage(Image image, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!image) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float initialValue = image.fillAmount;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!image) yield break;

                    image.fillAmount = Mathf.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!image) yield break;
            image.fillAmount = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region TextMeshProUGUI

        /// <summary>
        /// Scales numerical text of all TextMeshProUGUIs on a gameObject using the Mathf.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with TextMeshProUGUIs whose numerical text to scale.</param>
        /// <param name="targetValue">Target numerical text of the TextMeshProUGUIs.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleNumericalText(GameObject gameObject, int targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<TextMeshProUGUI> texts = gameObject.GetAllComponents<TextMeshProUGUI>(gameObject);

            if (texts.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<int> initialValues = new();
            List<string> initialWrappers = new();

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i].text.TryParseForemostInteger(out int integer)) continue;
                initialValues.Add(integer);
                initialWrappers.Add(texts[i].text.GeneralizeForemostInteger());
            }

            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < texts.Count; i++) {
                        if (!texts[i]) continue;

                        int currentValue = (int)Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));

                        texts[i].text = initialWrappers[i].ReplaceWith(currentValue);
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i]) continue;
                texts[i].text = initialWrappers[i].ReplaceWith(targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales numerical text of a list of TextMeshProUGUIs using the Mathf.Lerp method.
        /// </summary>
        /// <param name="texts">List of TextMeshProUGUIs whose numerical text to scale.</param>
        /// <param name="targetValue">Target numerical text of the TextMeshProUGUIs.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleNumericalText(List<TextMeshProUGUI> texts, int targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (texts.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<int> initialValues = new();
            List<string> initialWrappers = new();

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i].text.TryParseForemostInteger(out int integer)) continue;
                initialValues.Add(integer);
                initialWrappers.Add(texts[i].text.GeneralizeForemostInteger());
            }

            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < texts.Count; i++) {
                        if (!texts[i]) continue;

                        int current = (int)Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));

                        texts[i].text = initialWrappers[i].ReplaceWith(current);
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i]) continue;
                texts[i].text = initialWrappers[i].ReplaceWith(targetValue);
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales numerical text of a TextMeshProUGUI using the Mathf.Lerp method.
        /// </summary>
        /// <param name="text">TextMeshProUGUI whose numerical text to scale.</param>
        /// <param name="targetValue">Target numerical text of the TextMeshProUGUI.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleNumericalText(TextMeshProUGUI text, int targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!text) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();

            if (!text.text.TryParseForemostInteger(out int initialValue)) yield break;
            string initialWrapper = text.text.GeneralizeForemostInteger();
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!text) yield break;

                    int current = (int)Mathf.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    text.text = initialWrapper.ReplaceWith(current);
                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!text) yield break;
            text.text = initialWrapper.ReplaceWith(targetValue);
            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the fontSize of all TextMeshProUGUIs on a gameObject using the Mathf.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with TextMeshProUGUIs whose fontSize to scale.</param>
        /// <param name="targetValue">Target fontSize of the TextMeshProUGUIs.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleFontSize(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<TextMeshProUGUI> texts = gameObject.GetAllComponents<TextMeshProUGUI>(gameObject);

            if (texts.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < texts.Count; i++) initialValues.Add(texts[i].fontSize);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < texts.Count; i++) {
                        if (!texts[i]) continue;

                        texts[i].fontSize = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i]) continue;
                texts[i].fontSize = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the fontSize of a list of TextMeshProUGUIs using the Mathf.Lerp method.
        /// </summary>
        /// <param name="texts">List of TextMeshProUGUIs whose fontSize to scale.</param>
        /// <param name="targetValue">Target fontSize of the TextMeshProUGUIs.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleFontSize(List<TextMeshProUGUI> texts, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (texts.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < texts.Count; i++) initialValues.Add(texts[i].fontSize);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < texts.Count; i++) {
                        if (!texts[i]) continue;

                        texts[i].fontSize = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < texts.Count; i++) {
                if (!texts[i]) continue;
                texts[i].fontSize = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the fontSize of a TextMeshProUGUI using the Mathf.Lerp method.
        /// </summary>
        /// <param name="text">TextMeshProUGUI whose fontSize to scale.</param>
        /// <param name="targetValue">Target fontSize of the TextMeshProUGUI.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleFontSize(TextMeshProUGUI text, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!text) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float initialValue = text.fontSize;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!text) yield break;

                    text.fontSize = Mathf.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!text) yield break;
            text.fontSize = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region Light

        /// <summary>
        /// Scales the intensity of all Lights on a gameObject using the Mathf.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with Lights whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the Lights.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleLightIntensity(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!gameObject) yield break;
            List<Light> lights = gameObject.GetAllComponents<Light>(gameObject);

            if (lights.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < lights.Count; i++) initialValues.Add(lights[i].intensity);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < lights.Count; i++) {
                        if (!lights[i]) continue;

                        lights[i].intensity = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < lights.Count; i++) {
                if (!lights[i]) continue;
                lights[i].intensity = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the intensity of a list of Lights using the Mathf.Lerp method.
        /// </summary>
        /// <param name="lights">List of Lights whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the Lights.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleLightIntensity(List<Light> lights, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (lights.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < lights.Count; i++) initialValues.Add(lights[i].intensity);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < lights.Count; i++) {
                        if (!lights[i]) continue;

                        lights[i].intensity = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < lights.Count; i++) {
                if (!lights[i]) continue;
                lights[i].intensity = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the intensity of a Light using the Mathf.Lerp method.
        /// </summary>
        /// <param name="light">Light whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the Light.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleLightIntensity(Light light, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (!light) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float initialValue = light.intensity;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!light) yield break;

                    light.intensity = Mathf.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!light) yield break;
            light.intensity = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region ReflectionProbe

        /// <summary>
        /// Scales the intensity of all ReflectionProbes on a gameObject using the Mathf.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with ReflectionProbes whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the ReflectionProbes.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleReflectionProbeIntensity(GameObject gameObject, float targetValue,
            float duration, AnimationCurve animationCurve, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!gameObject) yield break;
            List<ReflectionProbe> reflectionProbes = gameObject.GetAllComponents<ReflectionProbe>(gameObject);

            if (reflectionProbes.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < reflectionProbes.Count; i++) initialValues.Add(reflectionProbes[i].intensity);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < reflectionProbes.Count; i++) {
                        if (!reflectionProbes[i]) continue;

                        reflectionProbes[i].intensity = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < reflectionProbes.Count; i++) {
                if (!reflectionProbes[i]) continue;
                reflectionProbes[i].intensity = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the intensity of a list of ReflectionProbes using the Mathf.Lerp method.
        /// </summary>
        /// <param name="reflectionProbes">List of ReflectionProbes whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the ReflectionProbes.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleReflectionProbeIntensity(List<ReflectionProbe> reflectionProbes,
            float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null) {
            if (reflectionProbes.IsNullOrEmpty()) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new();
            for (int i = 0; i < reflectionProbes.Count; i++) initialValues.Add(reflectionProbes[i].intensity);
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    for (int i = 0; i < reflectionProbes.Count; i++) {
                        if (!reflectionProbes[i]) continue;

                        reflectionProbes[i].intensity = Mathf.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            for (int i = 0; i < reflectionProbes.Count; i++) {
                if (!reflectionProbes[i]) continue;
                reflectionProbes[i].intensity = targetValue;
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Scales the intensity of a ReflectionProbe using the Mathf.Lerp method.
        /// </summary>
        /// <param name="reflectionProbe">ReflectionProbe whose intensity to scale.</param>
        /// <param name="targetValue">Target intensity of the ReflectionProbe.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator ScaleReflectionProbeIntensity(ReflectionProbe reflectionProbe, float targetValue,
            float duration, AnimationCurve animationCurve, Action onEnd = null, float delay = 0f,
            Action onStart = null) {
            if (!reflectionProbe) yield break;

            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float initialValue = reflectionProbe.intensity;
            float elapsedTime = 0;

            if (duration > 0)
                while (elapsedTime < duration) {
                    if (!reflectionProbe) yield break;

                    reflectionProbe.intensity = Mathf.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));

                    elapsedTime += Time.deltaTime;

                    yield return null;
                }

            if (!reflectionProbe) yield break;
            reflectionProbe.intensity = targetValue;
            onEnd?.Invoke();
        }

        #endregion

        #region More...

        /*

        /// <summary>
        /// 📝 the 📄 of all 📁 on a gameObject using the 📘.Lerp method.
        /// </summary>
        /// <param name="gameObject">GameObject with 📁 whose 📄 to 📝.</param>
        /// <param name="targetValue">Target 📄 of the 📁.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator 📝📁📄(GameObject gameObject, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null)
        {
            if (gameObject£) yield break;
            List<📁> 📁 = gameObject.GetAllComponents<📁>(gameObject);
            if (📁.IsNullOrEmpty()) yield break;
            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new List<float>();
            for (int i = 0; i < 📁.Count; i++)
                initialValues.Add(📁[i].📄);
            float elapsedTime = 0;
            if (duration > 0)
                while (elapsedTime < duration)
                {
                    for (int i = 0; i < 📁.Count; i++)
                    {
                        if (📁[i]£) continue;
                        📁[i].📄 = 📘.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

            for (int i = 0; i < 📁.Count; i++)
            {
                if (📁[i]£) continue;
                📁[i].📄 = targetValue;
            }
            onEnd?.Invoke();
        }

        /// <summary>
        /// 📝 the 📄 of a list of 📁 using the 📘.Lerp method.
        /// </summary>
        /// <param name="📁">List of 📁 whose 📄 to 📝.</param>
        /// <param name="targetValue">Target 📄 of the 📁.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator 📝📁📄(List<📁> 📁, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null)
        {
            if (📁.IsNullOrEmpty()) yield break;
            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            List<float> initialValues = new List<float>();
            for (int i = 0; i < 📁.Count; i++)
                initialValues.Add(📁[i].📄);
            float elapsedTime = 0;
            if (duration > 0)
                while (elapsedTime < duration)
                {
                    for (int i = 0; i < 📁.Count; i++)
                    {
                        if (📁[i]£) continue;
                        📁[i].📄 = 📘.Lerp(initialValues[i], targetValue,
                            animationCurve.Evaluate(elapsedTime / duration));
                    }

                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

            for (int i = 0; i < 📁.Count; i++)
            {
                if (📁[i]£) continue;
                📁[i].📄 = targetValue;
            }
            onEnd?.Invoke();
        }

        /// <summary>
        /// 📝 the 📄 of a 📁 using the 📘.Lerp method.
        /// </summary>
        /// <param name="📁">📁 whose 📄 to 📝.</param>
        /// <param name="targetValue">Target 📄 of the 📁.</param>
        /// <param name="duration">Duration of the animation.</param>
        /// <param name="animationCurve">Animation curve of the animation.</param>
        /// <param name="onEnd">Action called upon the end of the animation.</param>
        /// <param name="delay">Delay prior to the animation.</param>
        /// <param name="onStart">Action called upon the start of the animation.</param>
        /// <returns>Awesome lerp animation.</returns>
        public static IEnumerator 📝📁📄(📁 📁, float targetValue, float duration,
            AnimationCurve animationCurve, Action onEnd = null, float delay = 0f, Action onStart = null)
        {
            if (📁£) yield break;
            if (delay > 0) yield return new WaitForSeconds(delay);
            onStart?.Invoke();
            float initialValue = 📁.📄;
            float elapsedTime = 0;
            if (duration > 0)
                while (elapsedTime < duration)
                {
                    if (📁£) yield break;
                    📁.📄 = 📘.Lerp(initialValue, targetValue,
                        animationCurve.Evaluate(elapsedTime / duration));
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

            if (📁£) yield break;
            📁.📄 = targetValue;
            onEnd?.Invoke();
        }

        */

        #endregion

    }

    /// <summary>
    /// MonoBehaviour with built-in LerpLibrary implementation.
    /// Author: Antreas Kouloumis
    /// Version: 1.0
    /// </summary>
    public class LerpBehaviour : MonoBehaviour {

        [Header("Lerp Properties"), SerializeField, Tooltip("Lerp duration."), Range(0, 5.0f)]
        public float lerpDuration = 0.25f;

        [SerializeField, Tooltip("Lerp animation curve (Defaults to ease-in-out).")]
        public AnimationCurve lerpAnimationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        protected void RestartCoroutine(ref IEnumerator cachedRoutine, IEnumerator routine) {
            if (cachedRoutine != null) StopCoroutine(cachedRoutine);
            cachedRoutine = routine;
            StartCoroutine(cachedRoutine);
        }

    }

}