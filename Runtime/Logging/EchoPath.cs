using System.IO;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// Turns a caller's script path into a namespace folder and a class name.
    /// Folders mirror namespaces, so the folder path stands in for the namespace without a stack trace.
    /// </summary>
    public static class EchoPath {

        private const int FallbackDepth = 3;

        public static void Parse(string file, out string group, out string name) {
            if (string.IsNullOrEmpty(file)) {
                group = "";
                name = "General";
                return;
            }

            string path = file.Replace('\\', '/');
            name = Path.GetFileNameWithoutExtension(path);

            string relative = After(path, "/Assets/")
                ?? StripPackageHash(After(path, "/PackageCache/"))
                ?? After(path, "/Packages/")
                ?? LastFolders(path);

            int slash = relative.LastIndexOf('/');
            group = slash < 0 ? "" : relative.Substring(0, slash);
        }

        public static string Key(string group, string name) => string.IsNullOrEmpty(group) ? name : $"{group}/{name}";

        #region Internal Methods

        private static string After(string path, string marker) {
            int index = path.LastIndexOf(marker, System.StringComparison.OrdinalIgnoreCase);

            return index < 0 ? null : path.Substring(index + marker.Length);
        }

        private static string StripPackageHash(string relative) {
            if (relative == null) return null;

            int at = relative.IndexOf('@');
            int slash = relative.IndexOf('/');

            return at > 0 && (slash < 0 || at < slash) ? relative.Remove(at, (slash < 0 ? relative.Length : slash) - at) : relative;
        }

        private static string LastFolders(string path) {
            string[] parts = path.Split('/');
            int start = System.Math.Max(0, parts.Length - FallbackDepth - 1);

            return string.Join("/", parts, start, parts.Length - start);
        }

        #endregion

    }

}
