#if UNITY_EDITOR
using System.Collections.Generic;
using OpusGrade.DailyCarry.Collections;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Collections {

    /// <summary>
    /// Custom inspector for IndexTuple assets.
    /// </summary>
    public abstract class IndexTupleEditor<T> : Editor where T : Component, ICacheable {

        private List<int> _keys;
        private ReorderableList _list;
        private List<T> _values;

        private List<int> _secondaryKeys;
        private ReorderableList _secondaryList;
        private List<T> _secondaryValues;

        protected virtual string PrimaryLabel => "Primary";
        protected virtual string SecondaryLabel => "Secondary";

        protected virtual void OnEnable() {
            RefreshData();

            _list = CreateList(_keys, _values, PrimaryLabel);
            _secondaryList = CreateList(_secondaryKeys, _secondaryValues, SecondaryLabel);
        }

        private static ReorderableList CreateList(List<int> keys, List<T> values, string label) {
            return new ReorderableList(values, typeof(T), false, true, false, false) {
                elementHeight = EditorGUIUtility.singleLineHeight + 2,
                drawHeaderCallback = rect =>
                    EditorGUI.LabelField(rect, $"{label} [ {keys.Count} ]"),
                drawElementCallback = (rect, index, _, _) => {
                    rect.y += 2;
                    rect.height = EditorGUIUtility.singleLineHeight;
                    GUI.enabled = false;

                    try {
                        EditorGUI.ObjectField(rect, $"Element {keys[index]}", values[index], typeof(T), true);
                    } finally {
                        GUI.enabled = true;
                    }
                }
            };
        }

        protected virtual void RefreshData() {
            IndexTuple<T> data = (IndexTuple<T>)target;
            _keys = new List<int>(data.Elements.Keys);
            _values = new List<T>(data.Elements.Values);
            _secondaryKeys = new List<int>(data.SecondaryElements.Keys);
            _secondaryValues = new List<T>(data.SecondaryElements.Values);
        }

        public override void OnInspectorGUI() {
            IndexTuple<T> data = (IndexTuple<T>)target;

            DrawDefaultInspector();

            CleanNullEntries(data.Elements);
            CleanNullEntries(data.SecondaryElements);

            RefreshData();
            _list = CreateList(_keys, _values, PrimaryLabel);
            _secondaryList = CreateList(_secondaryKeys, _secondaryValues, SecondaryLabel);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"{typeof(T).Name} Index", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            _list.DoLayoutList();
            EditorGUILayout.Space();
            _secondaryList.DoLayoutList();
            Repaint();
        }

        private static void CleanNullEntries(Dictionary<int, T> elements) {
            List<int> keys = new(elements.Keys);

            for (int i = 0; i < keys.Count; i++) {
                int key = keys[i];

                if (!elements[key]) elements.Remove(key);
            }
        }

    }

}
#endif