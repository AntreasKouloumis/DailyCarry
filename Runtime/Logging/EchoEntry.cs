using System;

namespace OpusGrade.DailyCarry.Logging {

    public enum EchoLevel { Info, Warning, Error, Raise }

    /// <summary>
    /// One line logged through <see cref="Echo"/>.
    /// </summary>
    public readonly struct EchoEntry {

        public readonly DateTime time;
        public readonly EchoLevel level;
        public readonly string tagKey;
        public readonly string tagName;
        public readonly string message;
        public readonly string file;
        public readonly int line;

        public EchoEntry(DateTime time, EchoLevel level, string tagKey, string tagName, string message, string file, int line) {
            this.time = time;
            this.level = level;
            this.tagKey = tagKey;
            this.tagName = tagName;
            this.message = message;
            this.file = file;
            this.line = line;
        }

        /// <summary>Errors and Raise logs are always shown; Info and Warning follow their class switch.</summary>
        public bool IsAlwaysShown => level >= EchoLevel.Error;

        public string FileName => System.IO.Path.GetFileName(file);

        public override string ToString() => $"{time:HH:mm:ss} [{tagName}] {(level == EchoLevel.Info ? "" : level.ToString().ToUpperInvariant() + " ")}{message}";

    }

}
