using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// On-screen console for <see cref="Echo"/>, made for testing on a phone.
    /// Created automatically in the Editor and in development builds. Open it with the corner button,
    /// holding three fingers on the screen for half a second, or the backquote key.
    /// </summary>
    [AddComponentMenu("")]
    public class EchoView : MonoBehaviour {

        private const string ObjectName = "Echo";

        private static readonly Color PanelColor = new(0.04f, 0.05f, 0.06f, 0.94f);
        private static readonly Color LineColor = new(1f, 1f, 1f, 0.06f);
        private static readonly Color AccentColor = new(0.325f, 0.824f, 0.78f);
        private static readonly Color AccentTextColor = new(0.03f, 0.13f, 0.11f);
        private static readonly Color ButtonColor = new(0.11f, 0.13f, 0.15f);
        private static readonly Color MutedColor = new(0.43f, 0.46f, 0.48f);
        private static readonly Color TextColor = new(0.84f, 0.85f, 0.86f);
        private static readonly Color WarningTint = new(0.9f, 0.7f, 0.24f, 0.10f);
        private static readonly Color ErrorTint = new(0.9f, 0.3f, 0.3f, 0.14f);
        private static readonly Color SwitchOffColor = new(0.23f, 0.25f, 0.28f);
        private static readonly Color RaiseTint = new(0.325f, 0.824f, 0.78f, 0.16f);

        private const float HeaderHeight = 40f;
        private const float TabsHeight = 38f;
        private const float FooterHeight = 52f;
        private const float RowPadding = 6f;
        private const float SystemRowHeight = 40f;
        private const float HoldDuration = 0.5f;

        private enum Tab { Log, Tags }

        public bool IsOpen { get; private set; }

        private Tab _tab;
        private float _scale = 1f;
        private float _scroll;
        private bool _followBottom = true;
        private bool _dragging;
        private float _dragDistance;
        private float _holdTime;
        private bool _holdFired;

        private readonly List<EchoEntry> _entries = new();
        private readonly List<EchoTree.Row> _rows = new();
        private readonly List<float> _heights = new();
        private float _heightsWidth;
        private int _heightsCount = -1;
        private bool _dirty = true;

        private GUIStyle _title;
        private GUIStyle _text;
        private GUIStyle _muted;
        private GUIStyle _row;
        private GUIStyle _centered;
        private GUIStyle _accent;

        public void Toggle() => SetOpen(!IsOpen);

        public void SetOpen(bool open) {
            IsOpen = open;
            _followBottom = true;
            _dirty = true;
        }

        #region Internal Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateView() {
            if (!Application.isEditor && !(Debug.isDebugBuild && Echo.Settings.showInBuilds)) return;
            if (FindAnyObjectByType<EchoView>()) return;

            GameObject go = new(ObjectName);
            DontDestroyOnLoad(go);
            go.AddComponent<EchoView>();
        }

        private void OnEnable() {
            Echo.OnLogged += HandleLogged;
            Echo.OnChanged += HandleChanged;
        }

        private void OnDisable() {
            Echo.OnLogged -= HandleLogged;
            Echo.OnChanged -= HandleChanged;
        }

        private void HandleLogged(EchoEntry _) => _dirty = true;

        private void HandleChanged() => _dirty = true;

        private void Update() {
            if (!Echo.Settings.openWithThreeFingerHold) return;

            if (TouchCount() < 3) {
                _holdTime = 0f;
                _holdFired = false;
                return;
            }

            if (_holdFired) return;

            _holdTime += Time.unscaledDeltaTime;

            if (_holdTime < HoldDuration) return;

            Toggle();
            _holdFired = true;
        }

        private static int TouchCount() {
#if DAILYCARRY_INPUT_SYSTEM
            UnityEngine.InputSystem.Touchscreen screen = UnityEngine.InputSystem.Touchscreen.current;

            if (screen == null) return 0;

            int count = 0;

            foreach (UnityEngine.InputSystem.Controls.TouchControl touch in screen.touches)
                if (touch.press.isPressed) count++;

            return count;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.touchCount;
#else
            return 0;
#endif
        }

        private void OnGUI() {
            BuildStyles();

            Event e = Event.current;

            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.BackQuote) {
                Toggle();
                e.Use();
            }

            float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
            _scale = Application.isMobilePlatform ? Mathf.Clamp(dpi / 160f, 1f, 4f) : 1f;

            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(_scale, _scale, 1f));

            Rect safe = SafeArea();

            if (IsOpen) DrawPanel(safe);
            else if (Echo.Settings.showCornerButton) DrawCornerButton(safe);

            GUI.matrix = previous;
        }

        private Rect SafeArea() {
            Rect area = Screen.safeArea;

            return new Rect(area.x / _scale, (Screen.height - area.yMax) / _scale, area.width / _scale, area.height / _scale);
        }

        private void DrawCornerButton(Rect safe) {
            Rect rect = new(safe.xMax - 52f, safe.y + 8f, 44f, 26f);
            Fill(rect, new Color(0f, 0f, 0f, 0.55f), 6f);

            if (GUI.Button(rect, "DC", _centered)) SetOpen(true);
        }

        private void DrawPanel(Rect safe) {
            Rect panel = new(safe.x, safe.y + safe.height * 0.06f, safe.width, safe.height * 0.94f);
            Fill(panel, PanelColor);
            Fill(new Rect(panel.x, panel.y, panel.width, 1f), new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.35f));

            // Header
            Rect header = new(panel.x + 12f, panel.y, panel.width - 24f, HeaderHeight);
            GUI.Label(header, "Echo", _title);

            if (GUI.Button(new Rect(header.xMax - 36f, header.y, 36f, HeaderHeight), "✕", _centered)) SetOpen(false);

            // Tabs
            Rect tabs = new(panel.x + 10f, header.yMax, panel.width - 20f, TabsHeight);
            DrawTab(new Rect(tabs.x, tabs.y + 4f, 56f, 26f), "Log", Tab.Log);
            DrawTab(new Rect(tabs.x + 60f, tabs.y + 4f, 84f, 26f), "Tags", Tab.Tags);
            GUI.Label(new Rect(tabs.x + 150f, tabs.y, tabs.width - 150f, tabs.height), TabSummary(), _muted);
            Fill(new Rect(panel.x, tabs.yMax, panel.width, 1f), LineColor);

            // Body and footer
            Rect body = new(panel.x, tabs.yMax + 1f, panel.width, panel.yMax - tabs.yMax - 1f - FooterHeight);
            Rect footer = new(panel.x, body.yMax, panel.width, FooterHeight);
            Fill(new Rect(footer.x, footer.y, footer.width, 1f), LineColor);

            if (_tab == Tab.Log) {
                DrawLog(body);
                DrawLogFooter(footer);
            } else {
                DrawSystems(body);
                DrawSystemsFooter(footer);
            }
        }

        private void DrawTab(Rect rect, string label, Tab tab) {
            bool on = _tab == tab;

            if (on) Fill(rect, AccentColor, 13f);

            _accent.normal.textColor = on ? AccentTextColor : MutedColor;
            _accent.fontStyle = on ? FontStyle.Bold : FontStyle.Normal;

            if (GUI.Button(rect, label, _accent)) {
                _tab = tab;
                _scroll = 0f;
                _followBottom = tab == Tab.Log;
            }
        }

        private string TabSummary() {
            if (_tab == Tab.Tags) {
                int on = 0;

                foreach (EchoTag tag in Echo.Settings.tags)
                    if (tag.enabled) on++;

                return $"{on} of {Echo.Settings.tags.Count} on";
            }

            RefreshEntries();
            Echo.GetHiddenCounts(out int info, out int warnings);

            return $"{_entries.Count} shown · {info} info, {warnings} warnings hidden{(Echo.IsPaused ? " · paused" : "")}";
        }

        private void RefreshEntries() {
            if (!_dirty) return;

            Echo.GetEntries(_entries);
            _heightsCount = -1;
            _dirty = false;
        }

        private void DrawLog(Rect body) {
            RefreshEntries();

            float width = body.width - 20f;
            UpdateHeights(width);

            float content = 0f;

            foreach (float height in _heights)
                content += height;

            float max = Mathf.Max(0f, content - body.height);

            HandleScroll(body, max);

            if (_followBottom) _scroll = max;

            GUI.BeginGroup(body);
            float y = -_scroll;

            for (int i = 0; i < _entries.Count; i++) {
                float height = _heights[i];

                if (y + height >= 0f && y <= body.height) DrawEntry(new Rect(0f, y, body.width, height), _entries[i], width);

                y += height;
            }

            GUI.EndGroup();
        }

        private void UpdateHeights(float width) {
            if (_heightsCount == _entries.Count && Mathf.Approximately(_heightsWidth, width)) return;

            _heights.Clear();

            foreach (EchoEntry entry in _entries)
                _heights.Add(_text.CalcHeight(new GUIContent(EntryText(entry)), width) + RowPadding * 2f);

            _heightsCount = _entries.Count;
            _heightsWidth = width;
        }

        private void DrawEntry(Rect rect, EchoEntry entry, float width) {
            if (entry.level == EchoLevel.Warning) Fill(rect, WarningTint);
            else if (entry.level == EchoLevel.Error) Fill(rect, ErrorTint);
            else if (entry.level == EchoLevel.Raise) {
                Fill(rect, RaiseTint);
                Fill(new Rect(rect.x, rect.y, 3f, rect.height), AccentColor);
            }

            GUI.Label(new Rect(10f, rect.y + RowPadding, width, rect.height - RowPadding * 2f), EntryText(entry), _text);
            Fill(new Rect(0f, rect.yMax - 1f, rect.width, 1f), LineColor);
        }

        private static string EntryText(EchoEntry entry) =>
            $"<color=#6D747B>{entry.time:HH:mm:ss}</color>  <b>{Echo.ColoredTag(entry)}</b>  {(entry.level == EchoLevel.Raise ? "<b>" + entry.message + "</b>" : entry.message)}";

        private void HandleScroll(Rect body, float max) {
            Event e = Event.current;

            switch (e.type) {
                case EventType.MouseDown when body.Contains(e.mousePosition):
                    _dragging = true;
                    _dragDistance = 0f;
                    break;
                case EventType.MouseDrag when _dragging:
                    _scroll = Mathf.Clamp(_scroll - e.delta.y, 0f, max);
                    _dragDistance += Mathf.Abs(e.delta.y);
                    _followBottom = _scroll >= max - 1f;
                    e.Use();
                    break;
                case EventType.MouseUp:
                    _dragging = false;
                    break;
                case EventType.ScrollWheel when body.Contains(e.mousePosition):
                    _scroll = Mathf.Clamp(_scroll + e.delta.y * 20f, 0f, max);
                    _followBottom = _scroll >= max - 1f;
                    e.Use();
                    break;
            }
        }

        private void DrawLogFooter(Rect footer) {
            float x = footer.x + 10f;

            if (FooterButton(ref x, footer, "Clear")) Echo.Clear();
            if (FooterButton(ref x, footer, Echo.IsPaused ? "Resume" : "Pause")) Echo.IsPaused = !Echo.IsPaused;
            if (FooterButton(ref x, footer, "Copy")) GUIUtility.systemCopyBuffer = VisibleText();
        }

        private void DrawSystems(Rect body) {
            EchoTree.Build(Echo.Settings, _rows);
            float max = Mathf.Max(0f, _rows.Count * SystemRowHeight - body.height);

            HandleScroll(body, max);

            GUI.BeginGroup(body);

            for (int i = 0; i < _rows.Count; i++) {
                Rect row = new(0f, i * SystemRowHeight - _scroll, body.width, SystemRowHeight);

                if (row.yMax >= 0f && row.y <= body.height) DrawRow(row, _rows[i]);
            }

            GUI.EndGroup();

            if (_rows.Count == 0)
                GUI.Label(new Rect(body.x + 12f, body.y + 12f, body.width - 24f, 40f), "No tags yet. Each script appears here the first time it logs.", _muted);
        }

        private void DrawRow(Rect row, EchoTree.Row item) {
            float indent = 12f + item.depth * 14f;
            int state = item.isGroup ? Echo.Settings.GroupState(item.groupPath) : item.tag.enabled ? 1 : 0;
            bool on = state != 0;

            if (item.isGroup) {
                _row.fontStyle = FontStyle.Bold;
                _row.normal.textColor = on ? TextColor : MutedColor;
                GUI.Label(new Rect(row.x + indent, row.y, row.width - indent - 70f, row.height), item.label, _row);
                _row.fontStyle = FontStyle.Normal;
            } else {
                Color dot = item.tag.color;
                dot.a = on ? 1f : 0.35f;
                Fill(new Rect(row.x + indent, row.center.y - 4.5f, 9f, 9f), dot, 4.5f);

                _row.normal.textColor = on ? TextColor : MutedColor;
                GUI.Label(new Rect(row.x + indent + 16f, row.y, row.width - indent - 120f, row.height), item.label, _row);
                GUI.Label(new Rect(row.xMax - 96f, row.y, 40f, row.height), Echo.GetCount(item.tag.key).ToString(), _muted);
            }

            Rect track = new(row.xMax - 46f, row.center.y - 8.5f, 32f, 17f);
            Fill(track, state == 1 ? AccentColor : state == 2 ? new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.45f) : SwitchOffColor, 8.5f);

            float knobX = state == 1 ? track.xMax - 15f : state == 2 ? track.center.x - 6.5f : track.x + 2f;
            Fill(new Rect(knobX, track.y + 2f, 13f, 13f), on ? Color.white : MutedColor, 6.5f);

            Fill(new Rect(row.x, row.yMax - 1f, row.width, 1f), LineColor);

            if (!GUI.Button(row, GUIContent.none, GUIStyle.none) || _dragDistance >= 8f) return;

            if (item.isGroup) Echo.SetGroupEnabled(item.groupPath, state != 1);
            else Echo.SetTagEnabled(item.tag.key, !item.tag.enabled);
        }

        private void DrawSystemsFooter(Rect footer) {
            float x = footer.x + 10f;

            if (FooterButton(ref x, footer, "All on")) Echo.SetAll(true);
            if (FooterButton(ref x, footer, "All off")) Echo.SetAll(false);

            string note = Application.isEditor ? "Saved to EchoSettings" : "Saved on this device";
            GUI.Label(new Rect(x, footer.y, footer.xMax - x - 12f, footer.height), note, _muted);
        }

        private bool FooterButton(ref float x, Rect footer, string label) {
            float width = _centered.CalcSize(new GUIContent(label)).x + 24f;
            Rect rect = new(x, footer.y + 10f, width, 30f);
            x += width + 6f;

            Fill(rect, ButtonColor, 6f);

            return GUI.Button(rect, label, _centered);
        }

        private string VisibleText() {
            RefreshEntries();

            StringBuilder builder = new();

            foreach (EchoEntry entry in _entries)
                builder.AppendLine(entry.ToString());

            return builder.ToString();
        }

        private static void Fill(Rect rect, Color color, float radius = 0f) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);

        private void BuildStyles() {
            if (_text != null) return;

            _title = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _title.normal.textColor = new Color(0.91f, 0.91f, 0.91f);

            _text = new GUIStyle(GUI.skin.label) { fontSize = 12, richText = true, wordWrap = true, alignment = TextAnchor.UpperLeft, padding = new RectOffset() };
            _text.normal.textColor = TextColor;

            _muted = new GUIStyle(GUI.skin.label) { fontSize = 11, alignment = TextAnchor.MiddleRight, wordWrap = true };
            _muted.normal.textColor = MutedColor;

            _row = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleLeft };

            _centered = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
            _centered.normal.textColor = TextColor;

            _accent = new GUIStyle(_centered);
        }

        #endregion

    }

}
