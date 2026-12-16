#if UNITY_EDITOR
using OpusGrade.DailyCarry.Logging;
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Logging {

    /// <summary>
    /// Inspector for <see cref="EchoSettings"/> with All On / All Off and a shortcut to the Echo.
    /// </summary>
    [CustomEditor(typeof(EchoSettings))]
    public class EchoSettingsEditor : UnityEditor.Editor {

        public override void OnInspectorGUI() {
            EchoSettings settings = (EchoSettings)target;

            using (new EditorGUILayout.HorizontalScope()) {
                if (GUILayout.Button("All On")) SetAll(settings, true);
                if (GUILayout.Button("All Off")) SetAll(settings, false);
                if (GUILayout.Button("Open Echo")) EchoWindow.Open();
            }

            EditorGUILayout.HelpBox("Switches affect Info and Warning. Error and Raise always show.", MessageType.None);
            EditorGUILayout.Space();
            DrawDefaultInspector();
        }

        private static void SetAll(EchoSettings settings, bool enabled) {
            Undo.RecordObject(settings, enabled ? "Enable All Echo Tags" : "Disable All Echo Tags");

            if (Echo.Settings == settings) Echo.SetAll(enabled);
            else settings.SetAll(enabled);

            EditorUtility.SetDirty(settings);
        }

    }

}
#endif
