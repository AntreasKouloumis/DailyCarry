using UnityEngine;

namespace OpusGrade.DailyCarry.Templates {

    /// <summary>
    /// Template for MonoBehaviour scripts.
    /// </summary>
    public class MonoBehaviourTemplate : MonoBehaviour {

        [Header("Fields")]
        public bool startActive;

        [Header("References")]
        public Transform target;

        #region Internal Fields

        private bool _isActive;

        #endregion

        public Transform GetTarget() => target;

        #region Internal Methods

        /// <summary>
        /// Called from Start to initialise the script instance.
        /// </summary>
        private void Initialise() { }

        /// <summary>
        /// Called from Update to handle per-frame logic.
        /// </summary>
        private void Tick() { }

        /// <summary>
        /// Called from OnDestroy to dispose the script instance.
        /// </summary>
        private void Dispose() { }

        /// <summary>
        /// Called before the first frame update
        /// </summary>
        private void Start() => Initialise();

        /// <summary>
        /// Called once per frame (delete if unused).
        /// </summary>
        private void Update() => Tick();

        /// <summary>
        /// Called when the object is destroyed.
        /// </summary>
        private void OnDestroy() => Dispose();

        #endregion

    }

}