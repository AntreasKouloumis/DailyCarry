using System;
using UnityEngine;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// One logging class in Echo: the script it comes from, its colour and whether its Info and Warning logs are shown.
    /// </summary>
    [Serializable]
    public class EchoTag {

        [Tooltip("Namespace folder and class, for example Gameplay/Managers/BallManager.")]
        public string key;

        [Tooltip("Namespace folder, for example Gameplay/Managers.")]
        public string group;

        [Tooltip("Class (script file) name, shown as the tag.")]
        public string name;

        public Color color = Color.white;
        public bool enabled;

        public EchoTag(string key, string group, string name, Color color, bool enabled) {
            this.key = key;
            this.group = group;
            this.name = name;
            this.color = color;
            this.enabled = enabled;
        }

        public string HexColor => ColorUtility.ToHtmlStringRGB(color);

    }

    /// <summary>
    /// A namespace switch. New classes in a switched namespace start in the same state.
    /// </summary>
    [Serializable]
    public class EchoGroup {

        public string path;
        public bool enabled;

        public EchoGroup(string path, bool enabled) {
            this.path = path;
            this.enabled = enabled;
        }

    }

}
