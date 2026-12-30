using cysirt.kraken.core;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Parsed options of the collect command.
    /// </summary>
    public sealed record CyCommandCollectOptions
    {
        /// <summary>Collect all data sets; arguments of data set options given in addition apply.</summary>
        public bool All { get; init; }

        /// <summary>Collect AmCache data.</summary>
        public bool AmCache { get; init; }

        /// <summary>Collect Application Compatibility Cache data.</summary>
        public bool ApplicationCompatibilityCache { get; init; }

        /// <summary>Collect auto-start entries.</summary>
        public bool AutoStart { get; init; }

        /// <summary>Collect the browser history.</summary>
        public bool BrowserHistory { get; init; }

        /// <summary>Days of browser history to collect, null for all.</summary>
        public int? BrowserHistoryDays { get; init; }

        /// <summary>Collect DNS cache data.</summary>
        public bool DnsCache { get; init; }

        /// <summary>Collect driver data.</summary>
        public bool Driver { get; init; }

        /// <summary>Collect Windows Event Log data.</summary>
        public bool EventLog { get; init; }

        /// <summary>Add the rendered message text.</summary>
        public bool EventLogIncludeMessage { get; init; }

        /// <summary>Days of event log data to collect, null for all.</summary>
        public int? EventLogDays { get; init; }

        /// <summary>Collect logon sessions.</summary>
        public bool LogonSession { get; init; }

        /// <summary>Collect the network configuration.</summary>
        public bool NetworkConfiguration { get; init; }

        /// <summary>Collect Prefetch data.</summary>
        public bool Prefetch { get; init; }

        /// <summary>Days of prefetch files to collect by their last run, null for all.</summary>
        public int? PrefetchDays { get; init; }

        /// <summary>Collect running process data.</summary>
        public bool Process { get; init; }

        /// <summary>Collect Microsoft Defender and firewall settings.</summary>
        public bool SecurityConfiguration { get; init; }

        /// <summary>Collect Windows service data.</summary>
        public bool Service { get; init; }

        /// <summary>Collect TCP connection data.</summary>
        public bool TcpConnection { get; init; }

        /// <summary>Resolve the host names of TCP connection addresses (causes network traffic).</summary>
        public bool TcpConnectionResolveHosts { get; init; }

        /// <summary>Collect UDP endpoint data.</summary>
        public bool UdpConnection { get; init; }

        /// <summary>Resolve the host names of UDP endpoint addresses (causes network traffic).</summary>
        public bool UdpConnectionResolveHosts { get; init; }

        /// <summary>Collect USB devices.</summary>
        public bool UsbDevice { get; init; }

        /// <summary>Collect user account data.</summary>
        public bool UserAccount { get; init; }

        /// <summary>Collect the activity of the users.</summary>
        public bool UserActivity { get; init; }

        /// <summary>Collect USN Journal data.</summary>
        public bool UsnJournal { get; init; }

        /// <summary>Days of USN Journal changes to collect, null for all; the file listing is always complete.</summary>
        public int? UsnJournalDays { get; init; }

        /// <summary>Data sets without file objects ("no-file-object").</summary>
        public ICyCoreConfiguration.CollectOption NoFileObjects { get; init; }

        /// <summary>Additional data to include in the output.</summary>
        public string[]? Data { get; init; }

        /// <summary>Output directory.</summary>
        public DirectoryInfo? OutputDirectory { get; init; }

        /// <summary>Output formats and "compressed".</summary>
        public string[]? OutputFormat { get; init; }

        /// <summary>Hide the status line with the progress.</summary>
        public bool NoProgress { get; init; }

        /// <summary>Log levels to output.</summary>
        public string[]? Log { get; init; }

        /// <summary>Log file in addition to the console.</summary>
        public FileInfo? LogFile { get; init; }

        /// <summary>Process priority.</summary>
        public string? ProcessPriority { get; init; }
    }
}
