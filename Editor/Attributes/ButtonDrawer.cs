#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Attributes {

    /// <summary>
    /// Property drawer for ButtonAttribute.
    /// </summary>
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public class ButtonDrawer : Editor {

        public override void OnInspectorGUI() {
            DrawDefaultInspector();

            MethodInfo[] methods = target.GetType().GetMethods(
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.Public |
                BindingFlags.NonPublic
            );

            EditorGUILayout.Space();

            for (var index = 0; index < methods.Length; index++) {
                var method = methods[index];
                ButtonAttribute attribute = method.GetCustomAttribute<ButtonAttribute>();

                if (attribute == null) continue;

                if (method.GetParameters().Length > 0) {
                    EditorGUILayout.HelpBox(
                        $"[Button] '{method.Name}' must have no parameters.",
                        MessageType.Warning
                    );

                    continue;
                }

                string label = string.IsNullOrEmpty(attribute.label) ? method.Name : attribute.label;
                if (GUILayout.Button(label)) method.Invoke(target, null);
            }
        }

    }

}
#endif