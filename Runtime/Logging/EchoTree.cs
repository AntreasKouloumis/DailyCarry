using System.Collections.Generic;

namespace OpusGrade.DailyCarry.Logging {

    /// <summary>
    /// Flattens the tags into rows for the Tags tab: namespace folders with their scripts underneath.
    /// The folder path every class shares is left out to keep the tree short.
    /// </summary>
    public static class EchoTree {

        public readonly struct Row {

            public readonly bool isGroup;
            public readonly int depth;
            public readonly string label;
            public readonly string groupPath;
            public readonly EchoTag tag;

            public Row(bool isGroup, int depth, string label, string groupPath, EchoTag tag) {
                this.isGroup = isGroup;
                this.depth = depth;
                this.label = label;
                this.groupPath = groupPath;
                this.tag = tag;
            }

        }

        private static readonly List<EchoTag> Sorted = new();

        public static void Build(EchoSettings settings, List<Row> rows, ICollection<string> collapsed = null) {
            rows.Clear();
            Sorted.Clear();
            Sorted.AddRange(settings.tags);
            Sorted.Sort((a, b) => string.CompareOrdinal(a.key, b.key));

            string prefix = settings.CommonGroupPrefix();
            int skip = prefix.Length == 0 ? 0 : prefix.Split('/').Length;
            List<string> open = new();

            foreach (EchoTag tag in Sorted) {
                string[] parts = tag.group.Length == 0 ? new string[0] : tag.group.Split('/');
                int shared = 0;

                while (shared < open.Count && shared + skip < parts.Length && open[shared] == parts[shared + skip]) shared++;

                open.RemoveRange(shared, open.Count - shared);

                for (int i = skip + shared; i < parts.Length; i++) {
                    string path = string.Join("/", parts, 0, i + 1);

                    if (!IsHidden(path, collapsed)) rows.Add(new Row(true, i - skip, parts[i], path, null));

                    open.Add(parts[i]);
                }

                if (!IsHidden(tag.group, collapsed, true)) rows.Add(new Row(false, parts.Length - skip, tag.name, tag.group, tag));
            }
        }

        private static bool IsHidden(string path, ICollection<string> collapsed, bool inclusive = false) {
            if (collapsed == null || collapsed.Count == 0) return false;

            foreach (string folder in collapsed)
                if (inclusive ? path == folder || path.StartsWith(folder + "/") : path.StartsWith(folder + "/")) return true;

            return false;
        }

    }

}
