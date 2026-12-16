#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Attributes {

    /// <summary>
    /// Property drawer for ReadOnlyAttribute.
    /// </summary>
    [CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
    public class ReadOnlyDrawer : PropertyDrawer {

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) => EditorGUI.GetPropertyHeight(property, label, true);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            GUI.enabled = false;

            try {
                EditorGUI.PropertyField(position, property, label, true);
            } finally {
                GUI.enabled = true;
            }
        }

    }

}
#endif