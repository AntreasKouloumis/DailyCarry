#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace OpusGrade.DailyCarry.Editors.Folders {

    /// <summary>
    /// Colour-codes folders in the Unity project window.
    /// </summary>
    [InitializeOnLoad]
    internal static class UnityFolderColourCoder {

        private const float TintAlpha = 0.35f;

        private static readonly Dictionary<string, Color> Colors = new() {
            // Root (black)
            { "AntreasKouloumis", new Color(0.00f, 0.00f, 0.00f) },
            { "Libraries", new Color(0.00f, 0.00f, 0.00f) },
            { "Packages", new Color(0.00f, 0.00f, 0.00f) },

            // Assets (warm)
            { "Materials", new Color(0.92f, 0.43f, 0.20f) }, // orange
            { "Meshes", new Color(0.77f, 0.27f, 0.23f) }, // brick red
            { "Prefabs", new Color(0.78f, 0.30f, 0.48f) }, // rose
            { "Scenes", new Color(0.85f, 0.65f, 0.20f) }, // ochre
            { "Sprites", new Color(0.88f, 0.49f, 0.36f) }, // coral
            { "Fonts", new Color(0.62f, 0.38f, 0.22f) }, // brown
            { "Rendering", new Color(0.72f, 0.56f, 0.22f) }, // amber
            { "Animations", new Color(0.72f, 0.38f, 0.18f) }, // burnt orange
            { "Cameras", new Color(0.78f, 0.55f, 0.31f) }, // tan

            // Concepts (cool, no blue)
            { "Data", new Color(0.42f, 0.31f, 0.67f) }, // indigo-violet
            { "Gui", new Color(0.57f, 0.40f, 0.72f) }, // violet
            { "Scripts", new Color(0.27f, 0.66f, 0.43f) }, // green
            { "Editors", new Color(0.72f, 0.47f, 0.69f) }, // mauve
            { "Gameplay", new Color(0.20f, 0.61f, 0.52f) }, // teal
            { "Management", new Color(0.46f, 0.62f, 0.34f) }, // sage
            { "Managers", new Color(0.42f, 0.66f, 0.48f) }, // sage green
            { "Handlers", new Color(0.25f, 0.62f, 0.48f) }, // deeper teal-green
            { "Controllers", new Color(0.36f, 0.65f, 0.55f) } // sea green
        };

        private static readonly Color SpotlightColor = new(1.00f, 1.00f, 1.00f);

        static UnityFolderColourCoder() => EditorApplication.projectWindowItemOnGUI += Draw;

        private static void Draw(string guid, Rect rect) {
            if (Event.current.type != EventType.Repaint) return;

            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (!AssetDatabase.IsValidFolder(path)) return;

            string folderName = System.IO.Path.GetFileName(path);
            Color color;

            if (folderName.Contains("_"))
                color = SpotlightColor;
            else if (!Colors.TryGetValue(folderName, out color)) return;

            color.a = TintAlpha;

            // List rows are short; grid icons are square.
            bool isListRow = rect.height <= 20f;

            Rect iconRect = isListRow ? new Rect(rect.x, rect.y, rect.height, rect.height) : new Rect(rect.x, rect.y, rect.width, rect.width);

            EditorGUI.DrawRect(iconRect, color);

            if (!isListRow) return;

            // Leave Unity's label padding and selection highlight visible.
            Rect nameRect = new(
                rect.x + rect.height,
                rect.y,
                rect.width - rect.height,
                rect.height
            );

            EditorGUI.DrawRect(nameRect, color);
        }

    }

}
#endif