using System.CommandLine;

using cysirt.kraken.core;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Maps the parsed options to <see cref="CyCommandCollectOptions"/>.
    /// </summary>
    public sealed class CyCommandCollectBinder
    {
        #region Private Fields

        private readonly Option<bool> _all;
        private readonly Option<string[]> _amCache;
        private readonly Option<string[]> _applicationCompatibilityCache;
        private readonly Option<string[]> _autoStart;
        private readonly Option<string[]> _browserHistory;
        private readonly Option<bool> _dnsCache;
        private readonly Option<string[]> _driver;
        private readonly Option<string[]> _eventLog;
        private readonly Option<bool> _logonSession;
        private readonly Option<bool> _networkConfiguration;
        private readonly Option<string[]> _prefetch;
        private readonly Option<string[]> _process;
        private readonly Option<bool> _securityConfiguration;
        private readonly Option<string[]> _service;
        private readonly Option<string[]> _tcpConnection;
        private readonly Option<string[]> _udpConnection;
        private readonly Option<bool> _usbDevice;
        private readonly Option<bool> _userAccount;
        private readonly Option<string[]> _userActivity;
        private readonly Option<string[]> _usnJournal;
        private readonly Option<string[]> _data;
        private readonly Option<DirectoryInfo> _outputDirectory;
        private readonly Option<string[]> _outputFormat;
        private readonly Option<bool> _noProgress;
        private readonly Option<string[]> _log;
        private readonly Option<FileInfo> _logFile;
        private readonly Option<string> _processPriority;

        #endregion

        public CyCommandCollectBinder(
            Option<bool> all,
            Option<string[]> amCache,
            Option<string[]> applicationCompatibilityCache,
            Option<string[]> autoStart,
            Option<string[]> browserHistory,
            Option<bool> dnsCache,
            Option<string[]> driver,
            Option<string[]> eventLog,
            Option<bool> logonSession,
            Option<bool> networkConfiguration,
            Option<string[]> prefetch,
            Option<string[]> process,
            Option<bool> securityConfiguration,
            Option<string[]> service,
            Option<string[]> tcpConnection,
            Option<string[]> udpConnection,
            Option<bool> usbDevice,
            Option<bool> userAccount,
            Option<string[]> userActivity,
            Option<string[]> usnJournal,
            Option<string[]> data,
            Option<DirectoryInfo> outputDirectory,
            Option<string[]> outputFormat,
            Option<bool> noProgress,
            Option<string[]> log,
            Option<FileInfo> logFile,
            Option<string> processPriority)
        {
            _all = all;
            _amCache = amCache;
            _applicationCompatibilityCache = applicationCompatibilityCache;
            _autoStart = autoStart;
            _browserHistory = browserHistory;
            _dnsCache = dnsCache;
            _driver = driver;
            _eventLog = eventLog;
            _logonSession = logonSession;
            _networkConfiguration = networkConfiguration;
            _prefetch = prefetch;
            _process = process;
            _securityConfiguration = securityConfiguration;
            _service = service;
            _tcpConnection = tcpConnection;
            _udpConnection = udpConnection;
            _usbDevice = usbDevice;
            _userAccount = userAccount;
            _userActivity = userActivity;
            _usnJournal = usnJournal;
            _data = data;
            _outputDirectory = outputDirectory;
            _outputFormat = outputFormat;
            _noProgress = noProgress;
            _log = log;
            _logFile = logFile;
            _processPriority = processPriority;
        }

        /// <summary>
        /// Maps the parse result of the collect command.
        /// </summary>
        public CyCommandCollectOptions Bind(ParseResult parseResult)
        {
            ArgumentNullException.ThrowIfNull(parseResult);

            var browserHistory = Arguments(parseResult, _browserHistory);
            var eventLog = Arguments(parseResult, _eventLog);
            var prefetch = Arguments(parseResult, _prefetch);
            var tcpConnection = Arguments(parseResult, _tcpConnection);
            var udpConnection = Arguments(parseResult, _udpConnection);
            var usnJournal = Arguments(parseResult, _usnJournal);

            // Data sets with file references and their arguments
            (ICyCoreConfiguration.CollectOption DataSet, CyCommandArgumentValues Arguments)[] fileDataSets =
            [
                (ICyCoreConfiguration.CollectOption.AmCache, Arguments(parseResult, _amCache)),
                (ICyCoreConfiguration.CollectOption.ApplicationCompatibilityCache, Arguments(parseResult, _applicationCompatibilityCache)),
                (ICyCoreConfiguration.CollectOption.AutoStart, Arguments(parseResult, _autoStart)),
                (ICyCoreConfiguration.CollectOption.BrowserHistory, browserHistory),
                (ICyCoreConfiguration.CollectOption.Driver, Arguments(parseResult, _driver)),
                (ICyCoreConfiguration.CollectOption.EventLog, eventLog),
                (ICyCoreConfiguration.CollectOption.Prefetch, prefetch),
                (ICyCoreConfiguration.CollectOption.Process, Arguments(parseResult, _process)),
                (ICyCoreConfiguration.CollectOption.Service, Arguments(parseResult, _service)),
                (ICyCoreConfiguration.CollectOption.UserActivity, Arguments(parseResult, _userActivity)),
                (ICyCoreConfiguration.CollectOption.UsnJournal, usnJournal)
            ];

            return new CyCommandCollectOptions
            {
                All = parseResult.GetValue(_all),
                AmCache = IsGiven(parseResult, _amCache),
                ApplicationCompatibilityCache = IsGiven(parseResult, _applicationCompatibilityCache),
                AutoStart = IsGiven(parseResult, _autoStart),
                BrowserHistory = IsGiven(parseResult, _browserHistory),
                BrowserHistoryDays = browserHistory.GetInt(CyCommandConfiguration.Argument.Days),
                DnsCache = parseResult.GetValue(_dnsCache),
                Driver = IsGiven(parseResult, _driver),
                EventLog = IsGiven(parseResult, _eventLog),
                EventLogIncludeMessage = eventLog.Has(CyCommandConfiguration.EventLogOption.IncludeMessage),
                EventLogDays = eventLog.GetInt(CyCommandConfiguration.Argument.Days),
                LogonSession = parseResult.GetValue(_logonSession),
                NetworkConfiguration = parseResult.GetValue(_networkConfiguration),
                Prefetch = IsGiven(parseResult, _prefetch),
                PrefetchDays = prefetch.GetInt(CyCommandConfiguration.Argument.Days),
                Process = IsGiven(parseResult, _process),
                SecurityConfiguration = parseResult.GetValue(_securityConfiguration),
                Service = IsGiven(parseResult, _service),
                TcpConnection = IsGiven(parseResult, _tcpConnection),
                TcpConnectionResolveHosts = tcpConnection.Has(CyCommandConfiguration.ConnectionOption.ResolveHosts),
                UdpConnection = IsGiven(parseResult, _udpConnection),
                UdpConnectionResolveHosts = udpConnection.Has(CyCommandConfiguration.ConnectionOption.ResolveHosts),
                UsbDevice = parseResult.GetValue(_usbDevice),
                UserAccount = parseResult.GetValue(_userAccount),
                UserActivity = IsGiven(parseResult, _userActivity),
                UsnJournal = IsGiven(parseResult, _usnJournal),
                UsnJournalDays = usnJournal.GetInt(CyCommandConfiguration.Argument.Days),
                NoFileObjects = fileDataSets
                    .Where(item => item.Arguments.Has(CyCommandConfiguration.Argument.NoFileObject))
                    .Aggregate(ICyCoreConfiguration.CollectOption.None, (result, item) => result | item.DataSet),

                // Values in their defined spelling (accepted case-insensitive)
                Data = parseResult.GetValue(_data)?.Select(value => CyCommandOptions.Normalize(value,
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionExport,
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionImport)).ToArray(),
                OutputDirectory = parseResult.GetValue(_outputDirectory),
                OutputFormat = parseResult.GetValue(_outputFormat)?.Select(value => CyCommandOptions.Normalize(value,
                    CyCommandConfiguration.OutputFormat.Json,
                    CyCommandConfiguration.OutputFormat.JsonSplit,
                    CyCommandConfiguration.OutputFormat.Sqlite,
                    CyCommandConfiguration.OutputFormat.Compressed)).ToArray(),
                NoProgress = parseResult.GetValue(_noProgress),

                Log = parseResult.GetValue(_log)?.Select(value => CyCommandOptions.Normalize(value,
                    CyCommandConfiguration.LogLevel.Information,
                    CyCommandConfiguration.LogLevel.Warning,
                    CyCommandConfiguration.LogLevel.Error,
                    CyCommandConfiguration.LogLevel.Notice,
                    CyCommandConfiguration.LogLevel.Section,
                    CyCommandConfiguration.LogLevel.Debug)).ToArray(),
                LogFile = parseResult.GetValue(_logFile),
                ProcessPriority = parseResult.GetValue(_processPriority) is { } priority ? CyCommandOptions.Normalize(priority,
                    CyCommandConfiguration.ProcessPriority.Idle,
                    CyCommandConfiguration.ProcessPriority.Normal,
                    CyCommandConfiguration.ProcessPriority.High) : null
            };
        }

        private static CyCommandArgumentValues Arguments(ParseResult parseResult, Option<string[]> option) => CyCommandArgumentValues.Parse(parseResult.GetValue(option));

        // Also without arguments, e.g. "--event-log"
        private static bool IsGiven(ParseResult parseResult, Option option) => parseResult.GetResult(option) is { Implicit: false };
    }
}
