using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// Opt-in logger tagged by the calling class, grouped by its namespace folder. No tag to pass:
    /// <c>Echo.Info("Fetched PongBall")</c> in BallManager.cs is tagged [BallManager].
    /// Info and Warning show when their class is switched on. Error and Raise always show.
    /// </summary>
    public static class Echo {

        private const string RaiseLabel = "<b><color=#53D2C7>RAISE</color></b>";

        private static readonly object Lock = new();
        private static readonly List<EchoEntry> Buffer = new();
        private static readonly Dictionary<string, int> Counts = new();
        private static readonly Dictionary<string, EchoTag> TagsByFile = new();

        private static EchoSettings _settings;
        private static bool _searched;

        /// <summary>Called after a log is stored, on the thread that logged it.</summary>
        public static event Action<EchoEntry> OnLogged;

        /// <summary>Called after the logs are cleared or a switch changes.</summary>
        public static event Action OnChanged;

        public static bool IsPaused { get; set; }

        /// <summary>
        /// The settings in use. Loaded from Resources/EchoSettings, or an in-memory instance when there is none.
        /// </summary>
        public static EchoSettings Settings {
            get {
                if (_settings) return _settings;

                if (!_searched) {
                    _searched = true;
                    _settings = Resources.Load<EchoSettings>(EchoSettings.ResourcesPath);
                }

                if (!_settings) {
                    _settings = ScriptableObject.CreateInstance<EchoSettings>();
                    _settings.name = "EchoSettings (Runtime)";
                    _settings.hideFlags = HideFlags.DontSave;
                }

                _settings.ApplySavedSwitches();

                return _settings;
            }
            set {
                lock (Lock) {
                    _settings = value;
                    _searched = true;
                    TagsByFile.Clear();
                }

                OnChanged?.Invoke();
            }
        }

        /// <summary>Shown when the calling class is switched on.</summary>
        [HideInCallstack]
        public static void Info(string message, Object context = null, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
            Write(EchoLevel.Info, message, context, file, line);

        /// <summary>Shown when the calling class is switched on.</summary>
        [HideInCallstack]
        public static void Warning(string message, Object context = null, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
            Write(EchoLevel.Warning, message, context, file, line);

        /// <summary>Always shown.</summary>
        [HideInCallstack]
        public static void Error(string message, Object context = null, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
            Write(EchoLevel.Error, message, context, file, line);

        /// <summary>
        /// Always shown and highlighted, for whatever you are testing right now.
        /// Removed by the compiler outside the Editor and development builds.
        /// </summary>
        [HideInCallstack]
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Raise(string message, Object context = null, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
            Write(EchoLevel.Raise, message, context, file, line);

        /// <summary>Copies the logs into <paramref name="target"/>; pass false to include hidden ones.</summary>
        public static void GetEntries(List<EchoEntry> target, bool shownOnly = true) {
            target.Clear();

            lock (Lock) {
                EchoSettings settings = Settings;

                foreach (EchoEntry entry in Buffer)
                    if (!shownOnly || IsShown(entry, settings)) target.Add(entry);
            }
        }

        /// <summary>Info and Warning logs held back because their class is switched off.</summary>
        public static void GetHiddenCounts(out int info, out int warnings) {
            info = 0;
            warnings = 0;

            lock (Lock) {
                EchoSettings settings = Settings;

                foreach (EchoEntry entry in Buffer) {
                    if (IsShown(entry, settings)) continue;

                    if (entry.level == EchoLevel.Info) info++;
                    else warnings++;
                }
            }
        }

        public static int GetCount(string tagKey) {
            lock (Lock) return Counts.TryGetValue(tagKey, out int count) ? count : 0;
        }

        public static void SetTagEnabled(string key, bool enabled) {
            lock (Lock) Settings.SetTagEnabled(key, enabled);

            OnChanged?.Invoke();
        }

        public static void SetGroupEnabled(string path, bool enabled) {
            lock (Lock) Settings.SetGroupEnabled(path, enabled);

            OnChanged?.Invoke();
        }

        public static void SetAll(bool enabled) {
            lock (Lock) Settings.SetAll(enabled);

            OnChanged?.Invoke();
        }

        public static void Clear() {
            lock (Lock) {
                Buffer.Clear();
                Counts.Clear();
            }

            OnChanged?.Invoke();
        }

        /// <summary>Rich-text tag for a class, in its colour.</summary>
        public static string ColoredTag(EchoEntry entry) {
            EchoTag tag;

            lock (Lock) tag = Settings.Find(entry.tagKey);

            return tag == null ? $"[{entry.tagName}]" : $"<color=#{tag.HexColor}>[{tag.name}]</color>";
        }

        #region Internal Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() {
            lock (Lock) {
                _settings = null;
                _searched = false;
                TagsByFile.Clear();
            }

            IsPaused = false;
            Clear();
        }

        private static bool IsShown(EchoEntry entry, EchoSettings settings) => entry.IsAlwaysShown || settings.IsEnabled(entry.tagKey);

        [HideInCallstack]
        private static void Write(EchoLevel level, string message, Object context, string file, int line) {
            if (IsPaused) return;

            EchoEntry entry;
            bool shown;
            bool mirror;

            lock (Lock) {
                EchoSettings settings = Settings;
                EchoTag tag = Resolve(settings, file);

                entry = new EchoEntry(DateTime.Now, level, tag.key, tag.name, message, file, line);
                shown = IsShown(entry, settings);
                mirror = settings.mirrorToUnityConsole;

                Buffer.Add(entry);
                Counts[tag.key] = Counts.TryGetValue(tag.key, out int count) ? count + 1 : 1;

                int overflow = Buffer.Count - settings.maxEntries;

                if (overflow > 0) RemoveOldest(overflow);
            }

            if (shown && mirror) Mirror(entry, context);

            OnLogged?.Invoke(entry);
        }

        private static EchoTag Resolve(EchoSettings settings, string file) {
            if (TagsByFile.TryGetValue(file, out EchoTag tag)) return tag;

            EchoPath.Parse(file, out string group, out string name);
            tag = settings.GetOrAdd(group, name);
            TagsByFile[file] = tag;

            return tag;
        }

        private static void RemoveOldest(int amount) {
            for (int i = 0; i < amount; i++) {
                string key = Buffer[i].tagKey;

                if (Counts.TryGetValue(key, out int count)) Counts[key] = count - 1;
            }

            Buffer.RemoveRange(0, amount);
        }

        [HideInCallstack]
        private static void Mirror(EchoEntry entry, Object context) {
            string text = $"{ColoredTag(entry)} {entry.message}";

            switch (entry.level) {
                case EchoLevel.Warning:
                    Debug.LogWarning(text, context);
                    break;
                case EchoLevel.Error:
                    Debug.LogError(text, context);
                    break;
                case EchoLevel.Raise:
                    Debug.Log($"{RaiseLabel} {text}", context);
                    break;
                default:
                    Debug.Log(text, context);
                    break;
            }
        }

        #endregion

    }

}
