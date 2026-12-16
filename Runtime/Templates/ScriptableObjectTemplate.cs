using UnityEngine;
using UnityEngine.Events;

namespace OpusGrade.DailyCarry.Templates {

    /// <summary>
    /// Template for ScriptableObject scripts.
    /// </summary>
    [CreateAssetMenu(fileName = "ScriptableObjectTemplate", menuName = "AntreasKouloumis/ScriptableObjects/ScriptableObjectTemplate")]
    public class ScriptableObjectTemplate : ScriptableObject {

        [Header("Fields")]
        public bool isActive;

        [Header("References")]
        public Transform target;

        [Header("Events")]
        public UnityEvent onActive;

    }

}