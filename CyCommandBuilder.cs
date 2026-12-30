using System.CommandLine;

using cysirt.foundation;
using cysirt.kraken.core;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Builds the command line interface.
    /// </summary>
    internal sealed class CyCommandBuilder
    {
        private readonly List<Option> _collectOptions = [];
        private readonly List<Option> _globalOptions = [];

        // Data sets with arguments ("--event-log include-message days=7") are string arrays
        private Option<bool> _allOption = null!;
        private Option<string[]> _amCacheOption = null!;
        private Option<string[]> _applicationCompatibilityCacheOption = null!;
        private Option<string[]> _autoStartOption = null!;
        private Option<string[]> _browserHistoryOption = null!;
        private Option<bool> _dnsCacheOption = null!;
        private Option<string[]> _driverOption = null!;
        private Option<string[]> _eventLogOption = null!;
        private Option<bool> _logonSessionOption = null!;
        private Option<bool> _networkConfigurationOption = null!;
        private Option<string[]> _prefetchOption = null!;
        private Option<string[]> _processOption = null!;
        private Option<bool> _securityConfigurationOption = null!;
        private Option<string[]> _serviceOption = null!;
        private Option<string[]> _tcpConnectionOption = null!;
        private Option<string[]> _udpConnectionOption = null!;
        private Option<bool> _usbDeviceOption = null!;
        private Option<bool> _userAccountOption = null!;
        private Option<string[]> _userActivityOption = null!;
        private Option<string[]> _usnJournalOption = null!;
        private Option<string[]> _dataOption = null!;
        private Option<DirectoryInfo> _outputDirectoryOption = null!;
        private Option<string[]> _outputFormatOption = null!;
        private Option<bool> _noProgressOption = null!;
        private Option<string[]> _logOption = null!;
        private Option<FileInfo> _logFileOption = null!;
        private Option<string> _processPriorityOption = null!;

        /// <summary>
        /// Adds the options of the collect command: one option per data set, its settings are arguments (see <see cref="CyCommandOptions"/>).
        /// </summary>
        public CyCommandBuilder AddCollectOptions()
        {
            var resolveHosts = CyCommandArgument.Flag(CyCommandConfiguration.ConnectionOption.ResolveHosts,
                "resolves the host names of the connection addresses by reverse DNS lookups (causes network traffic, the owner of the DNS server of an address may notice the lookup)");

            _allOption = CreateBoolOption("--all", "Collect all forensic data sets using default settings, with the file data of all referenced files. A data set option given in addition sets the arguments of that data set, e.g. \"--all --usn-journal no-file-object\".");
            _amCacheOption = CyCommandOptions.CreateDataSetOption("--am-cache", "Collect AmCache data. Requires elevation.", CyCommandArgument.NoFileObject());
            _applicationCompatibilityCacheOption = CyCommandOptions.CreateDataSetOption("--application-compatibility-cache", "Collect Application Compatibility Cache data.", CyCommandArgument.NoFileObject());
            _autoStartOption = CyCommandOptions.CreateDataSetOption("--auto-start", "Collect auto-start entries (Run keys, Winlogon and other auto-start registry values, startup folders, scheduled tasks, PowerShell profiles, browser extensions).", CyCommandArgument.NoFileObject());
            _browserHistoryOption = CyCommandOptions.CreateDataSetOption("--browser-history",
                "Collect the browser history (visited URLs, visits, downloads) of Chromium-based browsers (Chrome, Edge, Brave, Vivaldi, Opera) and Firefox for all user profiles. Requires elevation for the profiles of other users.",
                CyCommandArgument.NoFileObject(),
                CyCommandArgument.Days("only the history of the last number of days (default: the whole history)"));
            _dnsCacheOption = CreateBoolOption("--dns-cache", "Collect DNS cache data. Requires elevation.");
            _driverOption = CyCommandOptions.CreateDataSetOption("--driver", "Collect driver data.", CyCommandArgument.NoFileObject());
            _eventLogOption = CyCommandOptions.CreateDataSetOption("--event-log",
                "Collect forensically relevant Windows Event Log data, with the file data of the files in the event data (e.g. of created processes). Requires elevation for the Security event log.",
                CyCommandArgument.Flag(CyCommandConfiguration.EventLogOption.IncludeMessage, "adds the rendered message text"),
                CyCommandArgument.NoFileObject(),
                CyCommandArgument.Days("only the events of the last number of days (default: all available events)"));
            _logonSessionOption = CreateBoolOption("--logon-session", "Collect the logon sessions (user, type, time) and terminal sessions with their clients. Requires elevation for the logon sessions of other users.");
            _networkConfigurationOption = CreateBoolOption("--network-configuration", "Collect the network configuration (adapters, routes, neighbor cache, hosts file, proxies, shares).");
            _prefetchOption = CyCommandOptions.CreateDataSetOption("--prefetch", "Collect Prefetch data, with the file data of the files loaded by the programs (often hundreds per program). Requires elevation.",
                CyCommandArgument.NoFileObject(),
                CyCommandArgument.Days("only the prefetch files with a run in the last number of days (default: all)"));
            _processOption = CyCommandOptions.CreateDataSetOption("--process", "Collect running process data, with the command lines (can contain passwords). Requires elevation for system processes.", CyCommandArgument.NoFileObject());
            _securityConfigurationOption = CreateBoolOption("--security-configuration", "Collect the state and exclusions of Microsoft Defender Antivirus and the profiles and rules of the Windows Firewall. Requires elevation for the exclusions.");
            _serviceOption = CyCommandOptions.CreateDataSetOption("--service", "Collect Windows service data. Requires elevation for service processes.", CyCommandArgument.NoFileObject());
            _tcpConnectionOption = CyCommandOptions.CreateDataSetOption("--tcp-connection", "Collect TCP connection data. Requires elevation to collect data for system processes.", resolveHosts);
            _udpConnectionOption = CyCommandOptions.CreateDataSetOption("--udp-connection", "Collect UDP endpoint data. Requires elevation to collect data for system processes.", resolveHosts);
            _usbDeviceOption = CreateBoolOption("--usb-device", "Collect the USB devices known to Windows, also those not connected anymore, with their first and last connection.");
            _userAccountOption = CreateBoolOption("--user-account", "Collect user account data.");
            _userActivityOption = CyCommandOptions.CreateDataSetOption("--user-activity",
                "Collect the activity of the users (started programs, Run dialog, recent files, Remote Desktop targets, PowerShell history), with the file data of the programs and files. The PowerShell history can contain passwords. Requires elevation for other users.",
                CyCommandArgument.NoFileObject());
            _usnJournalOption = CyCommandOptions.CreateDataSetOption("--usn-journal",
                "Collect USN Journal data (file listing of the volumes and change records), with the file data of the changed files that still exist. Requires elevation.",
                CyCommandArgument.NoFileObject(),
                CyCommandArgument.Days("only the changes of the last number of days, the file listing stays complete (default: all changes of the journal)"));

            // The help lists the data sets in the order of the collection
            _collectOptions.AddRange([
                _allOption,
                _tcpConnectionOption,
                _udpConnectionOption,
                _processOption,
                _dnsCacheOption,
                _networkConfigurationOption,
                _logonSessionOption,
                _serviceOption,
                _driverOption,
                _userAccountOption,
                _securityConfigurationOption,
                _usbDeviceOption,
                _autoStartOption,
                _applicationCompatibilityCacheOption,
                _amCacheOption,
                _prefetchOption,
                _userActivityOption,
                _browserHistoryOption,
                _eventLogOption,
                _usnJournalOption
            ]);

            _dataOption = new Option<string[]>("--data")
            {
                Description = "Specifies additional data to include in the output (for the modules of all data sets).",
                Arity = ArgumentArity.OneOrMore,
                AllowMultipleArgumentsPerToken = true,
                HelpName = string.Join("|",
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionExport,
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionImport)
            };
            CyCommandOptions.AcceptOnly(_dataOption,
                CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionExport,
                CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionImport);
            _collectOptions.Add(_dataOption);

            _outputDirectoryOption = new Option<DirectoryInfo>("--output-directory")
            {
                Description = "Specifies the output directory for collected data.",
                Required = true
            };
            _collectOptions.Add(_outputDirectoryOption);

            _outputFormatOption = CreateOutputFormatOption();
            _collectOptions.Add(_outputFormatOption);

            _noProgressOption = CreateBoolOption("--no-progress", "Do not show the status line with the progress (spinner, current collector, elapsed time) below the log entries.");
            _collectOptions.Add(_noProgressOption);

            return this;
        }

        /// <summary>
        /// Adds the options of all commands (logging, process priority).
        /// </summary>
        public CyCommandBuilder AddGlobalOptions()
        {
            _logOption = new Option<string[]>("--log-level")
            {
                Description = "Specifies which log levels to output.",
                DefaultValueFactory = _ => CyCommandConfiguration.DefaultLogLevel,
                Recursive = true,
                AllowMultipleArgumentsPerToken = true,
                HelpName = string.Join("|",
                    CyCommandConfiguration.LogLevel.Information,
                    CyCommandConfiguration.LogLevel.Warning,
                    CyCommandConfiguration.LogLevel.Error,
                    CyCommandConfiguration.LogLevel.Notice,
                    CyCommandConfiguration.LogLevel.Section,
                    CyCommandConfiguration.LogLevel.Debug)
            };

            CyCommandOptions.AcceptOnly(_logOption,
                CyCommandConfiguration.LogLevel.Information,
                CyCommandConfiguration.LogLevel.Warning,
                CyCommandConfiguration.LogLevel.Error,
                CyCommandConfiguration.LogLevel.Notice,
                CyCommandConfiguration.LogLevel.Section,
                CyCommandConfiguration.LogLevel.Debug);

            _globalOptions.Add(_logOption);

            _logFileOption = new Option<FileInfo>("--log-file")
            {
                Description = "Specifies the log file for output (in addition to console).",
                Recursive = true
            };
            _globalOptions.Add(_logFileOption);

            _processPriorityOption = new Option<string>("--process-priority")
            {
                Description = "Sets the priority of the process.",
                DefaultValueFactory = _ => CyCommandConfiguration.ProcessPriority.Normal,
                Recursive = true,
                HelpName = string.Join("|",
                    CyCommandConfiguration.ProcessPriority.Idle,
                    CyCommandConfiguration.ProcessPriority.Normal,
                    CyCommandConfiguration.ProcessPriority.High)
            };

            CyCommandOptions.AcceptOnly(_processPriorityOption,
                CyCommandConfiguration.ProcessPriority.Idle,
                CyCommandConfiguration.ProcessPriority.Normal,
                CyCommandConfiguration.ProcessPriority.High);

            _globalOptions.Add(_processPriorityOption);

            return this;
        }

        /// <summary>
        /// Builds the root command with the collect and unleash commands.
        /// </summary>
        public RootCommand Build()
        {
            var rootCommand = new RootCommand("cysirt.kraken.console - Forensic data collection tool.");

            // Recursive options apply to all subcommands
            foreach (var option in _globalOptions)
            {
                rootCommand.Options.Add(option);
            }

            var collectCommand = new Command("collect", "Collect forensic data.");
            var unleashCommand = new Command("unleash", "Same as \"collect\", available for the nerds among us.");

            foreach (var option in _collectOptions)
            {
                collectCommand.Add(option);
                unleashCommand.Add(option);
            }

            var binder = CreateBinder();
            collectCommand.SetAction(parseResult => ProcessCollectCommand(binder.Bind(parseResult)));
            unleashCommand.SetAction(parseResult => ProcessCollectCommand(binder.Bind(parseResult)));

            rootCommand.Subcommands.Add(collectCommand);
            rootCommand.Subcommands.Add(unleashCommand);

            return rootCommand;
        }

        private static Option<bool> CreateBoolOption(string name, string description) =>
            new(name) { Description = description };

        // Several formats at once, "compressed" applies to all of them
        private static Option<string[]> CreateOutputFormatOption()
        {
            string[] formats = [CyCommandConfiguration.OutputFormat.Json, CyCommandConfiguration.OutputFormat.JsonSplit, CyCommandConfiguration.OutputFormat.Sqlite];

            var option = new Option<string[]>("--output-format")
            {
                Description = $"Specifies the output formats: \"{CyCommandConfiguration.OutputFormat.Json}\" (all data sets in {CyStorageFileNames.Json}), " +
                              $"\"{CyCommandConfiguration.OutputFormat.JsonSplit}\" (one JSON file per data set), " +
                              $"\"{CyCommandConfiguration.OutputFormat.Sqlite}\" (all data sets in the SQLite database {CyStorageFileNames.Sqlite}), several at once; " +
                              $"\"{CyCommandConfiguration.OutputFormat.Compressed}\" zips the files of the formats, with \"{CyCommandConfiguration.OutputFormat.Sqlite}\" if no format is given.",
                DefaultValueFactory = _ => [CyCommandConfiguration.OutputFormat.Sqlite],
                Arity = ArgumentArity.OneOrMore,
                AllowMultipleArgumentsPerToken = true,
                HelpName = string.Join("|", [.. formats, CyCommandConfiguration.OutputFormat.Compressed])
            };

            CyCommandOptions.AcceptOnly(option, [.. formats, CyCommandConfiguration.OutputFormat.Compressed]);

            option.Validators.Add(result =>
            {
                var given = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var token in result.Tokens)
                {
                    if (!given.Add(token.Value))
                    {
                        result.AddError($"Argument \"{token.Value}\" of --output-format is given more than once");
                    }
                }

                if (given.Contains(CyCommandConfiguration.OutputFormat.Json) && given.Contains(CyCommandConfiguration.OutputFormat.JsonSplit))
                {
                    result.AddError($"Arguments \"{CyCommandConfiguration.OutputFormat.Json}\" and \"{CyCommandConfiguration.OutputFormat.JsonSplit}\" of --output-format exclude each other (the same data twice)");
                }
            });

            return option;
        }

        private CyCommandCollectBinder CreateBinder()
        {
            return new CyCommandCollectBinder(
                _allOption,
                _amCacheOption,
                _applicationCompatibilityCacheOption,
                _autoStartOption,
                _browserHistoryOption,
                _dnsCacheOption,
                _driverOption,
                _eventLogOption,
                _logonSessionOption,
                _networkConfigurationOption,
                _prefetchOption,
                _processOption,
                _securityConfigurationOption,
                _serviceOption,
                _tcpConnectionOption,
                _udpConnectionOption,
                _usbDeviceOption,
                _userAccountOption,
                _userActivityOption,
                _usnJournalOption,
                _dataOption,
                _outputDirectoryOption,
                _outputFormatOption,
                _noProgressOption,
                _logOption,
                _logFileOption,
                _processPriorityOption);
        }

        // Returns the exit code instead of calling Environment.Exit, so the caller can shut down logging
        private static int ProcessCollectCommand(CyCommandCollectOptions options)
        {
            try
            {
                return CyCommandProcessor.ProcessCollectOptions(options);
            }
            catch (Exception e)
            {
                CyLog.Error($"Command processing failed (reason: \"{e.ToMessage()}\")");
                return CyCommandConfiguration.ExitCode.Error;
            }
        }
    }
}
