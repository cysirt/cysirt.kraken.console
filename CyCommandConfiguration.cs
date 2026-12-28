namespace cysirt.kraken.console
{
    /// <summary>
    /// Command line constants.
    /// </summary>
    internal static class CyCommandConfiguration
    {
        public static class DataOption
        {
            public const string IncludePortableExecutableFunctionExport = "include-portable-executable-function-export";
            public const string IncludePortableExecutableFunctionImport = "include-portable-executable-function-import";
        }

        /// <summary>
        /// Arguments with the same meaning for all data sets.
        /// </summary>
        public static class Argument
        {
            /// <summary>"days=&lt;days&gt;": the last number of days.</summary>
            public const string Days = "days";

            /// <summary>Without the file data of the referenced files.</summary>
            public const string NoFileObject = "no-file-object";
        }

        public static class EventLogOption
        {
            public const string IncludeMessage = "include-message";
        }

        /// <summary>
        /// Arguments of TCP connections and UDP endpoints.
        /// </summary>
        public static class ConnectionOption
        {
            public const string ResolveHosts = "resolve-hosts";
        }

        public static class LogLevel
        {
            public const string Debug = "debug";
            public const string Error = "error";
            public const string Information = "information";
            public const string Notice = "notice";
            public const string Section = "section";
            public const string Warning = "warning";
        }

        public static class OutputFormat
        {
            /// <summary>All data sets in one JSON file.</summary>
            public const string Json = "json";

            /// <summary>One JSON file per data set.</summary>
            public const string JsonSplit = "json-split";

            /// <summary>All data sets in one SQLite database.</summary>
            public const string Sqlite = "sqlite";

            /// <summary>Zips the files of the formats.</summary>
            public const string Compressed = "compressed";
        }

        public static class ExitCode
        {
            /// <summary>All collectors succeeded.</summary>
            public const int Success = 0;

            /// <summary>Invalid command line or fatal error, nothing was collected.</summary>
            public const int Error = 1;

            /// <summary>At least one collector failed or returned no data.</summary>
            public const int CollectorsFailed = 2;

            /// <summary>Cancelled with Ctrl+C, the output and the log file of the run are removed.</summary>
            public const int Cancelled = 3;
        }

        public static class ProcessPriority
        {
            public const string High = "high";
            public const string Idle = "idle";
            public const string Normal = "normal";
        }

        /// <summary>
        /// Default log levels, with debug in debug builds.
        /// </summary>
        public static readonly string[] DefaultLogLevel = [
            LogLevel.Information,
            LogLevel.Warning,
            LogLevel.Error,
            LogLevel.Notice,
            LogLevel.Section
#if DEBUG
            ,LogLevel.Debug
#endif
        ];
    }
}
