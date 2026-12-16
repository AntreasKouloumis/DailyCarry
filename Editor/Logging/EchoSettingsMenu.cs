#if UNITY_EDITOR
using System.IO;
using OpusGrade.DailyCarry.Logging;
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Logging {

    /// <summary>
    /// Tools > DailyCarry > Echo Settings: selects the Echo settings asset, creating it in Assets/Resources if needed.
    /// </summary>
    internal static class EchoSettingsMenu {

        private const string FolderPath = "Assets/Resources";
        private const string AssetPath = FolderPath + "/" + EchoSettings.ResourcesPath + ".asset";

        [MenuItem("Tools/DailyCarry/Echo Settings", false, 41)]
        public static void SelectOrCreate() {
            EchoSettings settings = Resources.Load<EchoSettings>(EchoSettings.ResourcesPath);

            if (!settings) {
                Directory.CreateDirectory(FolderPath);
                settings = ScriptableObject.CreateInstance<EchoSettings>();

                // Keep classes that logged before the asset existed.
                EchoSettings current = Echo.Settings;

                foreach (EchoTag tag in current.tags)
                    settings.tags.Add(new EchoTag(tag.key, tag.group, tag.name, tag.color, tag.enabled));

                foreach (EchoGroup group in current.groups)
                    settings.groups.Add(new EchoGroup(group.path, group.enabled));

                settings.enableNewTags = current.enableNewTags;

                AssetDatabase.CreateAsset(settings, AssetPath);
                AssetDatabase.SaveAssets();
                Echo.Settings = settings;
            }

            Selection.activeObject = settings;
            EditorGUIUtility.PingObject(settings);
        }

    }

}
#endif
