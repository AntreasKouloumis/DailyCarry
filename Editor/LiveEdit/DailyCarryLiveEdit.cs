using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
using Debug = UnityEngine.Debug;
#if UNITY_6000_3_OR_NEWER
using UnityEditor.Toolbars;
#endif

namespace OpusGrade.DailyCarry.Editors.LiveEdit {

    /// <summary>
    /// Switches this project's DailyCarry dependency between the released git version and a local clone
    /// you can edit live. Toolbar button next to Play, plus Tools > DailyCarry.
    /// </summary>
    public static class DailyCarryLiveEdit {

        public const string PackageName = "com.opusgrade.dailycarry";
        public const string RepoUrl = "https://github.com/AntreasKouloumis/DailyCarry.git";

        internal const string DialogTitle = "DailyCarry";
        internal const string MenuRoot = "Tools/DailyCarry/";
        private const string ClonePathKey = "OpusGrade.DailyCarry.LocalClonePath";
        private const string LastReleaseKey = "OpusGrade.DailyCarry.LastRelease";

        private static string ProjectRoot => Path.GetDirectoryName(Application.dataPath);
        private static string PackagesDir => Path.Combine(ProjectRoot, "Packages");
        private static string ManifestPath => Path.Combine(PackagesDir, "manifest.json");

        /// <summary>Folder of the local DailyCarry git clone. Defaults to a sibling of this project.</summary>
        public static string LocalClonePath {
            get => EditorPrefs.GetString(ClonePathKey, Path.GetFullPath(Path.Combine(ProjectRoot, "..", "OpusGrade", "DailyCarry")));
            set => EditorPrefs.SetString(ClonePathKey, value);
        }

        public static bool IsLive => ReadDependency()?.StartsWith("file:", StringComparison.Ordinal) == true;

        public static string StatusLabel => IsLive ? "DailyCarry: LIVE" : $"DailyCarry: {ReleasedVersion ?? "not installed"}";

        private static string ReleasedVersion {
            get {
                string dependency = ReadDependency();
                if (dependency == null) return null;

                int hash = dependency.LastIndexOf('#');

                return hash >= 0 ? dependency.Substring(hash + 1) : dependency;
            }
        }

        #region Toolbar and menu

#if UNITY_6000_3_OR_NEWER
        [MainToolbarElement("OpusGrade/DailyCarry", defaultDockPosition = MainToolbarDockPosition.Middle)]
        public static MainToolbarElement ToolbarButton() {
            string tooltip = IsLive
                ? $"Editing DailyCarry live from {LocalClonePath}. Click to switch back to the released version."
                : "Using the released DailyCarry version. Click to edit it live from your local clone.";

            return new MainToolbarButton(new MainToolbarContent(StatusLabel, tooltip), Toggle);
        }
#endif

        public static void Toggle() {
            if (IsLive) UseReleased();
            else GoLive();
        }

        [MenuItem(MenuRoot + "Edit Live", false, 0)]
        public static void GoLive() {
            if (IsLive) {
                Debug.Log("DailyCarry: already live.");

                return;
            }

            string clone = LocalClonePath;

            if (!File.Exists(Path.Combine(clone, "package.json"))) {
                if (!EditorUtility.DisplayDialog(DialogTitle, $"No local clone found at:\n{clone}\n\nClone {RepoUrl} there now?", "Clone", "Cancel")) return;

                if (!RunGit($"clone \"{RepoUrl}\" \"{clone}\"", ProjectRoot, out string cloneOutput)) {
                    EditorUtility.DisplayDialog(DialogTitle, "git clone failed:\n\n" + cloneOutput, "OK");

                    return;
                }
            }

            string current = ReadDependency();
            if (!string.IsNullOrEmpty(current)) EditorPrefs.SetString(LastReleaseKey, current);

            WriteDependency("file:" + ToManifestPath(clone));
            Debug.Log($"DailyCarry: now LIVE from {clone}. Edits there apply to this project immediately.");
        }

        [MenuItem(MenuRoot + "Use Released Version", false, 1)]
        public static void UseReleased() {
            if (!IsLive) {
                Debug.Log($"DailyCarry: already on released {ReleasedVersion}.");

                return;
            }

            string clone = LocalClonePath;
            string tag = null;

            if (Directory.Exists(Path.Combine(clone, ".git"))) {
                RunGit("status --porcelain", clone, out string status);

                if (!string.IsNullOrWhiteSpace(status) &&
                    !EditorUtility.DisplayDialog(DialogTitle, "The local DailyCarry clone has uncommitted changes. They will not be in the released version.\n\nSwitch anyway?", "Switch", "Cancel"))
                    return;

                if (RunGit("describe --tags --abbrev=0", clone, out string described)) tag = described.Trim();

                if (tag != null) {
                    RunGit($"ls-remote --tags origin {tag}", clone, out string remoteTag);

                    if (string.IsNullOrWhiteSpace(remoteTag)) {
                        EditorUtility.DisplayDialog(DialogTitle, $"Tag {tag} is not on GitHub yet. In the DailyCarry folder run:\n\ngit push origin main --tags", "OK");

                        return;
                    }

                    RunGit($"rev-list -n 1 {tag}", clone, out string tagCommit);
                    RunGit("rev-parse HEAD", clone, out string head);

                    if (tagCommit.Trim() != head.Trim() &&
                        !EditorUtility.DisplayDialog(DialogTitle, $"You have commits newer than {tag}. Tag a new version to include them.\n\nSwitch to {tag} anyway?", "Switch", "Cancel"))
                        return;
                }
            }

            string target = tag != null ? $"{RepoUrl}#{tag}" : EditorPrefs.GetString(LastReleaseKey, null);

            if (string.IsNullOrEmpty(target) || target.StartsWith("file:", StringComparison.Ordinal)) {
                EditorUtility.DisplayDialog(DialogTitle, "No released version found. Tag one in the DailyCarry folder first:\n\ngit tag v1.0.0\ngit push origin main --tags", "OK");

                return;
            }

            WriteDependency(target);
            Debug.Log($"DailyCarry: now on released {target}.");
        }

        [MenuItem(MenuRoot + "Push Live Changes...", false, 10)]
        private static void PushLiveChanges() => DailyCarryPushWindow.Open();

        [MenuItem(MenuRoot + "Discard Live Changes", false, 11)]
        public static void DiscardLiveChanges() {
            string clone = LocalClonePath;
            RunGit("status --porcelain", clone, out string status);
            int changed = string.IsNullOrWhiteSpace(status) ? 0 : status.Trim().Split('\n').Length;

            string message = changed == 0
                ? "No uncommitted changes in the DailyCarry clone.\n\nSwitch back to the released version?"
                : $"Permanently discard {changed} changed file(s) in the DailyCarry clone, including new files, and switch back to the released version?\n\nThis cannot be undone.";

            if (!EditorUtility.DisplayDialog(DialogTitle, message, changed == 0 ? "Switch" : "Discard", "Cancel")) return;

            if (changed > 0) {
                RunGit("reset --hard HEAD", clone, out string resetOutput);
                RunGit("clean -fd", clone, out string cleanOutput);
                Debug.Log($"DailyCarry: discarded live changes.\n{resetOutput}{cleanOutput}");
            }

            UseReleased();
        }

        [MenuItem(MenuRoot + "Push Live Changes...", true)]
        private static bool CanPush() => HasLiveClone;

        [MenuItem(MenuRoot + "Discard Live Changes", true)]
        private static bool CanDiscard() => HasLiveClone;

        private static bool HasLiveClone => IsLive && Directory.Exists(Path.Combine(LocalClonePath, ".git"));

        [MenuItem(MenuRoot + "Edit Live", true)]
        private static bool CanGoLive() => !IsLive;

        [MenuItem(MenuRoot + "Use Released Version", true)]
        private static bool CanUseReleased() => IsLive;

        [MenuItem(MenuRoot + "Open Local Clone", false, 20)]
        private static void OpenLocalClone() => EditorUtility.RevealInFinder(Path.Combine(LocalClonePath, "package.json"));

        [MenuItem(MenuRoot + "Set Local Clone Folder...", false, 21)]
        private static void SetLocalClone() {
            string folder = EditorUtility.OpenFolderPanel("DailyCarry local clone folder", LocalClonePath, "");
            if (!string.IsNullOrEmpty(folder)) LocalClonePath = folder;
        }

        #endregion

        #region Internal Methods

        internal static string ReadDependency() {
            if (!File.Exists(ManifestPath)) return null;

            Match match = Regex.Match(File.ReadAllText(ManifestPath), "\"" + Regex.Escape(PackageName) + "\"\\s*:\\s*\"([^\"]*)\"");

            return match.Success ? match.Groups[1].Value : null;
        }

        internal static void WriteDependency(string value) {
            string json = File.ReadAllText(ManifestPath);
            string pattern = "(\"" + Regex.Escape(PackageName) + "\"\\s*:\\s*\")([^\"]*)(\")";

            json = Regex.IsMatch(json, pattern)
                ? Regex.Replace(json, pattern, m => m.Groups[1].Value + value + m.Groups[3].Value)
                : Regex.Replace(json, "(\"dependencies\"\\s*:\\s*\\{)", m => m.Groups[1].Value + "\n    \"" + PackageName + "\": \"" + value + "\",");

            File.WriteAllText(ManifestPath, json);
            Client.Resolve();
        }

        /// <summary>Path of the clone relative to the Packages folder (absolute if on another drive), with forward slashes.</summary>
        private static string ToManifestPath(string clone) {
            var from = new Uri(WithTrailingSlash(Path.GetFullPath(PackagesDir)));
            var to = new Uri(WithTrailingSlash(Path.GetFullPath(clone)));
            string relative = Uri.UnescapeDataString(from.MakeRelativeUri(to).ToString()).TrimEnd('/');

            if (relative.StartsWith("file:", StringComparison.Ordinal)) relative = Path.GetFullPath(clone);

            return relative.Replace('\\', '/');
        }

        private static string WithTrailingSlash(string path) =>
            path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ? path : path + Path.DirectorySeparatorChar;

        internal static bool RunGit(string arguments, string workingDirectory, out string output) {
            try {
                var info = new ProcessStartInfo("git", arguments) {
                    WorkingDirectory = workingDirectory,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                info.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";

                using Process process = Process.Start(info);
                var errorTask = process.StandardError.ReadToEndAsync();
                string standardOutput = process.StandardOutput.ReadToEnd();
                process.WaitForExit(60000);
                string standardError = errorTask.Result;

                bool success = process.HasExited && process.ExitCode == 0;
                output = success ? standardOutput : standardOutput + standardError;

                return success;
            } catch (Exception exception) {
                output = exception.Message;

                return false;
            }
        }

        #endregion

    }

}
