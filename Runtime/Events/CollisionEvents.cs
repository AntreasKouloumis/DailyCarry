using UnityEngine;
using UnityEngine.Events;

namespace OpusGrade.DailyCarry.Events {

    /// <summary>
    /// Forwards collision and trigger events via UnityEvents.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CollisionEvents : MonoBehaviour {

        public UnityEvent<Collision> onCollisionEnter = new();
        public UnityEvent<Collision> onCollisionStay = new();
        public UnityEvent<Collision> onCollisionExit = new();
        public UnityEvent<Collider> onTriggerEnter = new();
        public UnityEvent<Collider> onTriggerStay = new();
        public UnityEvent<Collider> onTriggerExit = new();
        private void OnCollisionEnter(Collision c) => onCollisionEnter?.Invoke(c);
        private void OnCollisionExit(Collision c) => onCollisionExit?.Invoke(c);
        private void OnCollisionStay(Collision c) => onCollisionStay?.Invoke(c);
        private void OnTriggerEnter(Collider c) => onTriggerEnter?.Invoke(c);
        private void OnTriggerExit(Collider c) => onTriggerExit?.Invoke(c);
        private void OnTriggerStay(Collider c) => onTriggerStay?.Invoke(c);

    }

}