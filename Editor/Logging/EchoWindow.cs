#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using OpusGrade.DailyCarry.Logging;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Logging {

    /// <summary>
    /// Editor window for <see cref="Echo"/>, styled like the Unity Console. Works in and out of Play Mode.
    /// Log tab: tagged logs, double-click opens the line in your IDE. Tags tab: namespace tree with switches.
    /// </summary>
    public class EchoWindow : EditorWindow {

        private const float RowHeight = 22f;
        private const string CollapsedKey = "OpusGrade.DailyCarry.Echo.Collapsed";

        private static readonly string[] TabNames = { "Log", "Tags" };
        private static readonly Color EvenRow = new(0.22f, 0.22f, 0.22f);
        private static readonly Color OddRow = new(0.24f, 0.24f, 0.24f);
        private static readonly Color SelectedRow = new(0.17f, 0.36f, 0.53f);
        private static readonly Color RaiseRow = new(0.2f, 0.36f, 0.34f);
        private static readonly Color Accent = new(0.325f, 0.824f, 0.78f);

        private enum Tab { Log, Tags }

        [SerializeField] private Tab tab;
        [SerializeField] private string search = "";
        [SerializeField] private bool raiseOnly;
        [SerializeField] private float detailHeight = 70f;

        private readonly List<EchoEntry> _entries = new();
        private readonly List<EchoEntry> _filtered = new();
        private readonly List<EchoTree.Row> _rows = new();
        private HashSet<string> _collapsed;
        private Vector2 _scroll;
        private Vector2 _detailScroll;
        private int _selected = -1;
        private int _raiseCount;
        private bool _dirty = true;
        private bool _followBottom = true;
        private bool _resizing;

        private GUIStyle _row;
        private GUIStyle _detail;
        private GUIContent _infoIcon;
        private GUIContent _warningIcon;
        private GUIContent _errorIcon;

        [MenuItem("Window/DailyCarry/Echo", false, 2200)]
        [MenuItem("Tools/DailyCarry/Echo", false, 40)]
        public static void Open() {
            EchoWindow window = GetWindow<EchoWindow>();
            window.titleContent = new GUIContent("Echo", EditorGUIUtility.IconContent("UnityEditor.ConsoleWindow").image);
            window.Show();
        }

        #region Internal Methods

        private void OnEnable() {
            Echo.OnLogged += HandleLogged;
            Echo.OnChanged += MarkDirty;
            _collapsed = new HashSet<string>(SessionState.GetString(CollapsedKey, "").Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries));
            _dirty = true;
        }

        private void OnDisable() {
            Echo.OnLogged -= HandleLogged;
            Echo.OnChanged -= MarkDirty;
        }

        private void HandleLogged(EchoEntry _) => _dirty = true;

        private void MarkDirty() => _dirty = true;

        private void OnInspectorUpdate() {
            if (_dirty) Repaint();
        }

        private void OnGUI() {
            BuildStyles();
            Refresh();
            DrawToolbar();

            if (tab == Tab.Log) DrawLog();
            else DrawTags();
        }

        private void Refresh() {
            if (!_dirty) return;

            _dirty = false;
            Echo.GetEntries(_entries);
            _filtered.Clear();
            _raiseCount = 0;

            foreach (EchoEntry entry in _entries) {
                if (entry.level == EchoLevel.Raise) _raiseCount++;
                if (Matches(entry)) _filtered.Add(entry);
            }

            if (_selected >= _filtered.Count) _selected = -1;
        }

        private bool Matches(EchoEntry entry) {
            if (raiseOnly && entry.level != EchoLevel.Raise) return false;
            if (string.IsNullOrEmpty(search)) return true;

            return entry.message.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.tagKey.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void DrawToolbar() {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar)) {
                Tab newTab = (Tab)GUILayout.Toolbar((int)tab, TabNames, EditorStyles.toolbarButton, GUILayout.Width(130f));

                if (newTab != tab) {
                    tab = newTab;
                    _scroll = Vector2.zero;
                }

                GUILayout.Space(6f);

                if (tab == Tab.Log) DrawLogToolbar();
                else DrawTagsToolbar();
            }
        }

        private void DrawLogToolbar() {
            if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(44f))) Echo.Clear();

            Echo.IsPaused = GUILayout.Toggle(Echo.IsPaused, "Pause", EditorStyles.toolbarButton, GUILayout.Width(46f));

            if (GUILayout.Button("Copy", EditorStyles.toolbarButton, GUILayout.Width(42f))) EditorGUIUtility.systemCopyBuffer = VisibleText();

            bool newRaiseOnly = GUILayout.Toggle(raiseOnly, $"Raise {_raiseCount}", EditorStyles.toolbarButton, GUILayout.Width(64f));

            if (newRaiseOnly != raiseOnly) {
                raiseOnly = newRaiseOnly;
                _dirty = true;
            }

            GUILayout.FlexibleSpace();

            string newSearch = GUILayout.TextField(search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(100f), GUILayout.MaxWidth(240f));

            if (newSearch != search) {
                search = newSearch;
                _dirty = true;
            }

            Echo.GetHiddenCounts(out int info, out int warnings);
            GUILayout.Label($"{_filtered.Count} shown · {info} info, {warnings} warnings hidden", EditorStyles.miniLabel);
        }

        private void DrawTagsToolbar() {
            if (GUILayout.Button("All On", EditorStyles.toolbarButton, GUILayout.Width(52f))) Echo.SetAll(true);
            if (GUILayout.Button("All Off", EditorStyles.toolbarButton, GUILayout.Width(52f))) Echo.SetAll(false);

            GUILayout.FlexibleSpace();
            GUILayout.Label("Switches affect Info and Warning. Error and Raise always show.", EditorStyles.miniLabel);

            if (GUILayout.Button("Select Settings", EditorStyles.toolbarButton)) EchoSettingsMenu.SelectOrCreate();
        }

        private void DrawLog() {
            Rect area = GUILayoutUtility.GetRect(0f, 100000f, 0f, 100000f);
            Rect list = new(area.x, area.y, area.width, area.height - detailHeight - 4f);
            Rect splitter = new(area.x, list.yMax, area.width, 4f);
            Rect detail = new(area.x, splitter.yMax, area.width, detailHeight);

            DrawList(list);
            DrawSplitter(splitter, area);
            DrawDetail(detail);
        }

        private void DrawList(Rect rect) {
            Rect view = new(0f, 0f, rect.width - 14f, Mathf.Max(rect.height, _filtered.Count * RowHeight));
            float maxScroll = Mathf.Max(0f, view.height - rect.height);

            if (_followBottom && Event.current.type == EventType.Layout) _scroll.y = maxScroll;

            _scroll = GUI.BeginScrollView(rect, _scroll, view);

            int first = Mathf.Max(0, Mathf.FloorToInt(_scroll.y / RowHeight));
            int last = Mathf.Min(_filtered.Count, first + Mathf.CeilToInt(rect.height / RowHeight) + 1);

            for (int i = first; i < last; i++)
                DrawRow(new Rect(0f, i * RowHeight, view.width, RowHeight), i);

            GUI.EndScrollView();

            if (Event.current.type == EventType.ScrollWheel && rect.Contains(Event.current.mousePosition)) _followBottom = false;
            else if (Event.current.type == EventType.Repaint) _followBottom = _scroll.y >= maxScroll - 1f;
        }

        private void DrawRow(Rect rect, int index) {
            EchoEntry entry = _filtered[index];
            Event e = Event.current;

            if (e.type == EventType.Repaint) {
                bool raise = entry.level == EchoLevel.Raise;
                Color background = index == _selected ? SelectedRow : raise ? RaiseRow : index % 2 == 0 ? EvenRow : OddRow;
                EditorGUI.DrawRect(rect, background);

                if (raise) EditorGUI.DrawRect(new Rect(rect.x, rect.y, 3f, rect.height), Accent);
            }

            GUI.Label(new Rect(rect.x + 4f, rect.y + 3f, 16f, 16f), IconFor(entry.level));
            GUI.Label(new Rect(rect.x + 24f, rect.y, rect.width - 28f, rect.height), RowText(entry), _row);

            if (e.type != EventType.MouseDown || !rect.Contains(e.mousePosition)) return;

            _selected = index;

            if (e.clickCount == 2 && !string.IsNullOrEmpty(entry.file)) InternalEditorUtility.OpenFileAtLineExternal(entry.file, entry.line);

            e.Use();
            Repaint();
        }

        private static string RowText(EchoEntry entry) {
            string message = FirstLine(entry.message);

            return entry.level == EchoLevel.Raise
                ? $"[{entry.time:HH:mm:ss}] {Echo.ColoredTag(entry)} <b>{message}</b>"
                : $"[{entry.time:HH:mm:ss}] {Echo.ColoredTag(entry)} {message}";
        }

        private static string FirstLine(string message) {
            int newline = message.IndexOf('\n');

            return newline < 0 ? message : message.Substring(0, newline);
        }

        private GUIContent IconFor(EchoLevel level) => level switch {
            EchoLevel.Warning => _warningIcon,
            EchoLevel.Error => _errorIcon,
            _ => _infoIcon
        };

        private void DrawSplitter(Rect splitter, Rect area) {
            EditorGUI.DrawRect(new Rect(splitter.x, splitter.y + 1f, splitter.width, 1f), new Color(0.1f, 0.1f, 0.1f));
            EditorGUIUtility.AddCursorRect(splitter, MouseCursor.ResizeVertical);

            Event e = Event.current;

            if (e.type == EventType.MouseDown && splitter.Contains(e.mousePosition)) {
                _resizing = true;
                e.Use();
            } else if (_resizing && e.type == EventType.MouseDrag) {
                detailHeight = Mathf.Clamp(area.yMax - e.mousePosition.y, 40f, area.height - 60f);
                e.Use();
                Repaint();
            } else if (e.type == EventType.MouseUp) {
                _resizing = false;
            }
        }

        private void DrawDetail(Rect rect) {
            if (_selected < 0 || _selected >= _filtered.Count) return;

            EchoEntry entry = _filtered[_selected];
            string text = $"{Echo.ColoredTag(entry)} {entry.message}\n{entry.time:yyyy-MM-dd HH:mm:ss.fff} · {entry.tagKey} · {entry.FileName}:{entry.line}";
            float height = _detail.CalcHeight(new GUIContent(text), rect.width - 20f);

            _detailScroll = GUI.BeginScrollView(rect, _detailScroll, new Rect(0f, 0f, rect.width - 14f, height + 8f));
            EditorGUI.SelectableLabel(new Rect(4f, 4f, rect.width - 20f, height), text, _detail);
            GUI.EndScrollView();
        }

        private void DrawTags() {
            EchoSettings settings = Echo.Settings;
            Rect area = GUILayoutUtility.GetRect(0f, 100000f, 0f, 100000f);

            if (settings.tags.Count == 0) {
                EditorGUI.HelpBox(new Rect(area.x + 6f, area.y + 6f, area.width - 12f, 38f), "No tags yet. Each script appears here the first time it logs.", MessageType.Info);
                return;
            }

            EchoTree.Build(settings, _rows, _collapsed);

            Rect view = new(0f, 0f, area.width - 14f, _rows.Count * RowHeight);
            _scroll = GUI.BeginScrollView(area, _scroll, view);

            for (int i = 0; i < _rows.Count; i++)
                DrawTagRow(new Rect(0f, i * RowHeight, view.width, RowHeight), _rows[i], i, settings);

            GUI.EndScrollView();
        }

        private void DrawTagRow(Rect rect, EchoTree.Row item, int index, EchoSettings settings) {
            if (Event.current.type == EventType.Repaint) EditorGUI.DrawRect(rect, index % 2 == 0 ? EvenRow : OddRow);

            float x = rect.x + 4f + item.depth * 14f;

            if (item.isGroup) {
                bool expanded = !_collapsed.Contains(item.groupPath);
                bool newExpanded = EditorGUI.Foldout(new Rect(x, rect.y + 2f, 14f, 18f), expanded, GUIContent.none, true);

                if (newExpanded != expanded) SetCollapsed(item.groupPath, !newExpanded);

                int state = settings.GroupState(item.groupPath);
                EditorGUI.showMixedValue = state == 2;
                bool on = EditorGUI.Toggle(new Rect(x + 14f, rect.y + 3f, 16f, 16f), state == 1);
                EditorGUI.showMixedValue = false;

                if (on != (state == 1)) Echo.SetGroupEnabled(item.groupPath, on);

                GUI.Label(new Rect(x + 34f, rect.y, rect.width - x - 34f, rect.height), item.label, EditorStyles.boldLabel);
                return;
            }

            EchoTag tag = item.tag;
            bool enabled = EditorGUI.Toggle(new Rect(x + 14f, rect.y + 3f, 16f, 16f), tag.enabled);

            if (enabled != tag.enabled) Echo.SetTagEnabled(tag.key, enabled);

            EditorGUI.BeginChangeCheck();
            Color color = EditorGUI.ColorField(new Rect(x + 34f, rect.y + 3f, 32f, 16f), GUIContent.none, tag.color, false, false, false);

            if (EditorGUI.EndChangeCheck()) {
                Undo.RecordObject(settings, "Change Echo Colour");
                tag.color = color;
                EditorUtility.SetDirty(settings);
                _dirty = true;
            }

            using (new EditorGUI.DisabledScope(!tag.enabled)) {
                GUI.Label(new Rect(x + 72f, rect.y, rect.width - x - 140f, rect.height), tag.name, EditorStyles.label);
                GUI.Label(new Rect(rect.xMax - 60f, rect.y, 54f, rect.height), Echo.GetCount(tag.key).ToString(), EditorStyles.miniLabel);
            }
        }

        private void SetCollapsed(string path, bool collapsed) {
            if (collapsed) _collapsed.Add(path);
            else _collapsed.Remove(path);

            SessionState.SetString(CollapsedKey, string.Join("|", _collapsed));
        }

        private string VisibleText() {
            StringBuilder builder = new();

            foreach (EchoEntry entry in _filtered)
                builder.AppendLine(entry.ToString());

            return builder.ToString();
        }

        private void BuildStyles() {
            if (_row != null) return;

            _row = new GUIStyle(EditorStyles.label) { richText = true, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _detail = new GUIStyle(EditorStyles.label) { richText = true, wordWrap = true, alignment = TextAnchor.UpperLeft };
            _infoIcon = EditorGUIUtility.IconContent("console.infoicon.sml");
            _warningIcon = EditorGUIUtility.IconContent("console.warnicon.sml");
            _errorIcon = EditorGUIUtility.IconContent("console.erroricon.sml");
        }

        #endregion

    }

}
#endif
