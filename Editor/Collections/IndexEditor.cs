#if UNITY_EDITOR
using System.Collections.Generic;
using OpusGrade.DailyCarry.Collections;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Collections {

    /// <summary>
    /// Custom inspector for Index assets.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class IndexEditor<T> : Editor where T : Object {

        private List<int> _keys;
        private ReorderableList _list;
        private List<T> _values;

        protected virtual void OnEnable() {
            RefreshData();

            _list = new ReorderableList(_values, typeof(T), false, true, false, false) {
                elementHeight = EditorGUIUtility.singleLineHeight + 2,
                drawHeaderCallback = rect =>
                    EditorGUI.LabelField(rect, $"Count [ {_keys.Count} ]"),
                drawElementCallback = (rect, index, _, _) => {
                    rect.y += 2;
                    rect.height = EditorGUIUtility.singleLineHeight;
                    GUI.enabled = false;

                    try {
                        EditorGUI.ObjectField(rect, $"Element {_keys[index]}", _values[index], typeof(T), true);
                    } finally {
                        GUI.enabled = true;
                    }
                }
            };
        }

        protected virtual void RefreshData() {
            Index<T> data = (Index<T>)target;
            _keys = new List<int>(data.Elements.Keys);
            _values = new List<T>(data.Elements.Values);
        }

        public override void OnInspectorGUI() {
            Index<T> data = (Index<T>)target;

            DrawDefaultInspector();

            List<int> keys = new(data.Elements.Keys);

            for (int i = 0; i < keys.Count; i++) {
                int key = keys[i];

                if (!data.Elements[key]) data.Elements.Remove(key);
            }

            RefreshData();
            _list.list = _values;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"{typeof(T).Name} Index", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            _list.DoLayoutList();
            Repaint();
        }

    }

}
#endif