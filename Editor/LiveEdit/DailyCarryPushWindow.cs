using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.LiveEdit {

    /// <summary>
    /// Commits the live DailyCarry clone, bumps the version, tags it, pushes to GitHub
    /// and switches this project back to the new released version.
    /// </summary>
    internal sealed class DailyCarryPushWindow : EditorWindow {

        private static readonly Regex VersionRegex = new Regex("\"version\"\\s*:\\s*\"(\\d+)\\.(\\d+)\\.(\\d+)\"");

        private string clone;
        private string currentVersion;
        private string version;
        private string message = "";
        private string changes;
        private string lastTag;
        private bool hasWork;
        private Vector2 scroll;

        public static void Open() {
            var window = GetWindow<DailyCarryPushWindow>(true, "Push Live DailyCarry Changes");
            window.minSize = new Vector2(460, 360);
            window.Refresh();
            window.ShowUtility();
        }

        private void Refresh() {
            clone = DailyCarryLiveEdit.LocalClonePath;

            DailyCarryLiveEdit.RunGit("status --porcelain", clone, out string status);
            changes = status.Trim();

            lastTag = DailyCarryLiveEdit.RunGit("describe --tags --abbrev=0", clone, out string described) ? described.Trim() : null;
            bool commitsAhead = false;

            if (lastTag != null) {
                DailyCarryLiveEdit.RunGit($"rev-list --count {lastTag}..HEAD", clone, out string count);
                commitsAhead = int.TryParse(count.Trim(), out int ahead) && ahead > 0;
            }

            hasWork = changes.Length > 0 || commitsAhead || lastTag == null;

            string packageJson = File.ReadAllText(Path.Combine(clone, "package.json"));
            Match match = VersionRegex.Match(packageJson);
            currentVersion = match.Success ? $"{match.Groups[1].Value}.{match.Groups[2].Value}.{match.Groups[3].Value}" : "0.0.0";
            version = match.Success ? $"{match.Groups[1].Value}.{match.Groups[2].Value}.{int.Parse(match.Groups[3].Value) + 1}" : "1.0.0";
        }

        private void OnGUI() {
            if (clone == null) Refresh();

            EditorGUILayout.LabelField("Local clone", clone, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField("Current version", $"{currentVersion}   (last tag: {lastTag ?? "none"})");
            EditorGUILayout.Space();

            if (!hasWork) {
                EditorGUILayout.HelpBox("No changes since the last release. Nothing to push.", MessageType.Info);

                if (GUILayout.Button("Switch back to released version", GUILayout.Height(28))) {
                    Close();
                    DailyCarryLiveEdit.UseReleased();
                }

                return;
            }

            EditorGUILayout.LabelField("Changed files", EditorStyles.boldLabel);
            scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(120));
            EditorGUILayout.LabelField(changes.Length > 0 ? changes : "(no uncommitted files, only unreleased commits)", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            version = EditorGUILayout.TextField("New version", version);
            EditorGUILayout.LabelField("What changed");
            message = EditorGUILayout.TextArea(message, GUILayout.MinHeight(50));

            bool validVersion = Regex.IsMatch(version ?? "", "^\\d+\\.\\d+\\.\\d+$");
            bool validMessage = !string.IsNullOrWhiteSpace(message);

            if (!validVersion) EditorGUILayout.HelpBox("Version must look like 1.2.3.", MessageType.Warning);

            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Refresh", GUILayout.Height(28))) Refresh();

            using (new EditorGUI.DisabledScope(!validVersion || !validMessage)) {
                if (GUILayout.Button($"Push & Release v{version}", GUILayout.Height(28))) PushAndRelease();
            }

            EditorGUILayout.EndHorizontal();
        }

        private void PushAndRelease() {
            string tag = $"v{version}";

            if (DailyCarryLiveEdit.RunGit($"rev-parse -q --verify refs/tags/{tag}", clone, out _)) {
                Fail($"Tag {tag} already exists. Pick a higher version.");

                return;
            }

            try {
                EditorUtility.DisplayProgressBar(DailyCarryLiveEdit.DialogTitle, "Updating package.json and CHANGELOG...", 0.1f);
                BumpVersion();
                PrependChangelog();

                string messageFile = Path.Combine(Path.GetTempPath(), "dailycarry-commit-message.txt");
                File.WriteAllText(messageFile, message.Trim() + "\n");

                EditorUtility.DisplayProgressBar(DailyCarryLiveEdit.DialogTitle, "Committing...", 0.3f);

                if (!DailyCarryLiveEdit.RunGit("add -A", clone, out string addOutput)) { Fail("git add failed:\n\n" + addOutput); return; }

                if (!DailyCarryLiveEdit.RunGit($"commit -F \"{messageFile}\"", clone, out string commitOutput)) { Fail("git commit failed:\n\n" + commitOutput); return; }

                if (!DailyCarryLiveEdit.RunGit($"tag {tag}", clone, out string tagOutput)) { Fail("git tag failed:\n\n" + tagOutput); return; }

                EditorUtility.DisplayProgressBar(DailyCarryLiveEdit.DialogTitle, "Pushing to GitHub...", 0.6f);

                if (!DailyCarryLiveEdit.RunGit("push origin HEAD", clone, out string pushOutput) ||
                    !DailyCarryLiveEdit.RunGit($"push origin {tag}", clone, out pushOutput)) {
                    Fail("Committed and tagged locally, but the push failed:\n\n" + pushOutput +
                         "\n\nRun AntreasKouloumis.bat to switch to your personal GitHub account, then in the DailyCarry folder run:\n\ngit push origin HEAD --tags\n\nYou are still in LIVE mode.");

                    return;
                }
            } finally {
                EditorUtility.ClearProgressBar();
            }

            DailyCarryLiveEdit.WriteDependency($"{DailyCarryLiveEdit.RepoUrl}#{tag}");
            Debug.Log($"DailyCarry: released {tag} and switched this project to it.");
            EditorUtility.DisplayDialog(DailyCarryLiveEdit.DialogTitle, $"Released {tag}.\n\nThis project now uses the released version. Commit the updated Packages/manifest.json and packages-lock.json in this project.", "OK");
            Close();
        }

        private void BumpVersion() {
            string path = Path.Combine(clone, "package.json");
            string json = File.ReadAllText(path);
            File.WriteAllText(path, Regex.Replace(json, "(\"version\"\\s*:\\s*\")[^\"]*(\")", "${1}" + version + "${2}"));
        }

        private void PrependChangelog() {
            string path = Path.Combine(clone, "CHANGELOG.md");
            string existing = File.Exists(path) ? File.ReadAllText(path) : "# Changelog\n";
            string entry = $"## [{version}] - {DateTime.Now:yyyy-MM-dd}\n";

            foreach (string line in message.Trim().Split('\n')) {
                string trimmed = line.Trim().TrimStart('-', '*', ' ');

                if (trimmed.Length > 0) entry += $"- {trimmed}\n";
            }

            int insertAt = existing.IndexOf("\n## ", StringComparison.Ordinal);
            existing = insertAt >= 0
                ? existing.Insert(insertAt + 1, entry + "\n")
                : existing.TrimEnd() + "\n\n" + entry;

            File.WriteAllText(path, existing);
        }

        private static void Fail(string text) {
            EditorUtility.ClearProgressBar();
            EditorUtility.DisplayDialog(DailyCarryLiveEdit.DialogTitle, text, "OK");
        }

    }

}
