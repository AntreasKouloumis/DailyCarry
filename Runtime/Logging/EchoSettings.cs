using System.Collections.Generic;
using UnityEngine;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// Settings for <see cref="Echo"/>: every class that has logged, grouped by namespace folder, with its colour
    /// and on/off switch, plus how the consoles behave. Load path: Resources/EchoSettings.
    /// </summary>
    [CreateAssetMenu(fileName = "EchoSettings", menuName = "AntreasKouloumis/Data/Logging/EchoSettings")]
    public class EchoSettings : ScriptableObject {

        public const string ResourcesPath = "EchoSettings";
        private const string PrefsPrefix = "OpusGrade.DailyCarry.Echo.";
        private const float GoldenRatio = 0.618034f;

        [Header("Tags")]
        [Tooltip("One per script, filled automatically the first time it logs. Switches only affect Info and Warning; Error and Raise are always shown.")]
        public List<EchoTag> tags = new();

        [Tooltip("Namespace switches. New classes in a switched namespace start in the same state.")]
        public List<EchoGroup> groups = new();

        [Header("Logging")]
        [Tooltip("Whether a script that logs for the first time starts switched on. Off keeps Info and Warning opt-in.")]
        public bool enableNewTags;

        [Tooltip("Also write shown logs to the Unity Console.")]
        public bool mirrorToUnityConsole = true;

        [Range(50, 5000)]
        public int maxEntries = 500;

        [Header("On-Screen Console")]
        [Tooltip("Create the on-screen console in development builds. Release builds never get it.")]
        public bool showInBuilds = true;

        [Tooltip("Hold three fingers on the screen for half a second to open or close the on-screen console.")]
        public bool openWithThreeFingerHold = true;

        [Tooltip("A small button in the top-right corner that opens the on-screen console. Off keeps the screen clear.")]
        public bool showCornerButton;

        private Dictionary<string, EchoTag> _map;
        private bool _prefsApplied;

        /// <summary>
        /// Returns the tag for this class, adding it if it is new. A new tag starts in the state of its nearest switched namespace.
        /// </summary>
        public EchoTag GetOrAdd(string group, string name) {
            EnsureMap();

            string key = EchoPath.Key(group, name);

            if (_map.TryGetValue(key, out EchoTag tag)) return tag;

            tag = new EchoTag(key, group, name, NextColor(tags.Count), InheritedState(group));
            tags.Add(tag);
            _map[key] = tag;
            MarkDirty();

            return tag;
        }

        public EchoTag Find(string key) {
            EnsureMap();
            _map.TryGetValue(key, out EchoTag tag);

            return tag;
        }

        public bool IsEnabled(string key) {
            EchoTag tag = Find(key);

            return tag != null && tag.enabled;
        }

        public void SetTagEnabled(string key, bool enabled) {
            EchoTag tag = Find(key);

            if (tag == null || tag.enabled == enabled) return;

            tag.enabled = enabled;
            SaveTag(tag);
        }

        /// <summary>Switches a namespace folder and every class under it.</summary>
        public void SetGroupEnabled(string path, bool enabled) {
            string prefix = path + "/";

            groups.RemoveAll(group => group.path.StartsWith(prefix));

            EchoGroup record = groups.Find(group => group.path == path);

            if (record == null) groups.Add(new EchoGroup(path, enabled));
            else record.enabled = enabled;

            SaveGroup(path, enabled);

            foreach (EchoTag tag in tags) {
                if (tag.group != path && !tag.group.StartsWith(prefix)) continue;

                tag.enabled = enabled;
                SaveTag(tag);
            }
        }

        public void SetAll(bool enabled) {
            groups.Clear();

            foreach (EchoTag tag in tags) {
                tag.enabled = enabled;
                SaveTag(tag);
            }

            enableNewTags = enabled;
            MarkDirty();
        }

        /// <summary>0 when every class under the folder is off, 1 when all are on, 2 when mixed.</summary>
        public int GroupState(string path) {
            string prefix = path + "/";
            bool anyOn = false;
            bool anyOff = false;

            foreach (EchoTag tag in tags) {
                if (tag.group != path && !tag.group.StartsWith(prefix)) continue;

                if (tag.enabled) anyOn = true;
                else anyOff = true;
            }

            return anyOn && anyOff ? 2 : anyOn ? 1 : 0;
        }

        /// <summary>The folder path every class shares, hidden in the consoles to keep the tree short.</summary>
        public string CommonGroupPrefix() {
            if (tags.Count == 0) return "";

            string[] common = tags[0].group.Split('/');
            int length = common.Length;

            foreach (EchoTag tag in tags) {
                string[] parts = tag.group.Split('/');
                int shared = 0;

                while (shared < length && shared < parts.Length && parts[shared] == common[shared]) shared++;

                length = shared;
            }

            // Keep at least one visible folder level.
            length = Mathf.Min(length, MinGroupDepth() - 1);

            return length <= 0 ? "" : string.Join("/", common, 0, length);
        }

        /// <summary>
        /// Applies switches saved on a device in an earlier session. Only used outside the Editor.
        /// </summary>
        public void ApplySavedSwitches() {
            if (Application.isEditor || _prefsApplied) return;

            _prefsApplied = true;

            foreach (EchoTag tag in tags)
                tag.enabled = PlayerPrefs.GetInt(PrefsPrefix + tag.key, tag.enabled ? 1 : 0) == 1;
        }

        public static Color NextColor(int index) => Color.HSVToRGB(index * GoldenRatio % 1f, 0.55f, 0.95f);

        #region Internal Methods

        private void OnEnable() => _map = null;

        private void OnValidate() => _map = null;

        private void EnsureMap() {
            if (_map != null) return;

            _map = new Dictionary<string, EchoTag>(tags.Count);

            foreach (EchoTag tag in tags)
                if (!string.IsNullOrEmpty(tag.key)) _map[tag.key] = tag;
        }

        private bool InheritedState(string group) {
            string path = group;

            while (true) {
                EchoGroup record = groups.Find(candidate => candidate.path == path);

                if (record != null) return record.enabled;

                string saved = PrefsPrefix + "group:" + path;

                if (!Application.isEditor && PlayerPrefs.HasKey(saved)) return PlayerPrefs.GetInt(saved) == 1;

                int slash = path.LastIndexOf('/');

                if (slash < 0) return enableNewTags;

                path = path.Substring(0, slash);
            }
        }

        private int MinGroupDepth() {
            int min = int.MaxValue;

            foreach (EchoTag tag in tags)
                min = Mathf.Min(min, tag.group.Length == 0 ? 0 : tag.group.Split('/').Length);

            return min;
        }

        private void SaveTag(EchoTag tag) {
            if (Application.isEditor) {
                MarkDirty();
                return;
            }

            PlayerPrefs.SetInt(PrefsPrefix + tag.key, tag.enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void SaveGroup(string path, bool enabled) {
            if (Application.isEditor) {
                MarkDirty();
                return;
            }

            PlayerPrefs.SetInt(PrefsPrefix + "group:" + path, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void MarkDirty() {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        #endregion

    }

}
