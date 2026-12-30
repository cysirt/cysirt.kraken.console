using System.Diagnostics;

using cysirt.foundation;
using cysirt.kraken.core;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Runs the collection for the parsed command line options.
    /// </summary>
    internal sealed class CyCommandProcessor
    {
        /// <summary>
        /// Validates the options, configures logging and runs the collection.
        /// </summary>
        /// <returns>The process exit code (see <see cref="CyCommandConfiguration.ExitCode"/>).</returns>
        public static int ProcessCollectOptions(CyCommandCollectOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (!ValidateOptions(options))
            {
                return CyCommandConfiguration.ExitCode.Error;
            }

            // Before the log file is opened: a cancel removes the log of the run as well
            var cleanup = CyCancelCleanup.Capture(options.OutputDirectory?.FullName, options.LogFile?.FullName);

            var fileLogProvider = ConfigureLogging(options);
            var config = BuildCoreConfiguration(options);

            CyConsole.EmitHeader(fileLogProvider);

            if (options.Data is { Length: > 0 } && !HasAnyModuleCollectOption(options))
            {
                CyLog.Warning("Option --data has no effect: no data set with modules (portable executables) is collected");
            }

            // Not with redirected output
            var consoleLogProvider = options.NoProgress ? null : CyConsole.ConsoleLogProvider;
            CyConsoleProgress? progress = null;

            if (consoleLogProvider != null)
            {
                config.Progress = progress = new CyConsoleProgress(consoleLogProvider);
                consoleLogProvider.StartStatus();
            }

            using var cancellation = new CancellationTokenSource();
            var cancelKeyPresses = 0;

            // The first Ctrl+C cancels and removes the output, the second ends the process at once
            void OnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
            {
                if (e.SpecialKey != ConsoleSpecialKey.ControlC)
                {
                    return;
                }

                if (Interlocked.Increment(ref cancelKeyPresses) == 1)
                {
                    e.Cancel = true;

                    CyLog.Warning("Cancelling (Ctrl+C): the running data set stops, the output and the log file are removed. Press Ctrl+C again to stop immediately and keep them.");
                    progress?.ShowCancelling();
                    cancellation.Cancel();

                    return;
                }

                CyLog.Warning($"Stopped immediately (Ctrl+C), the output in \"{config.OutputDirectory}\" is not removed");
                consoleLogProvider?.StopStatus();
                CyConsoleTerminal.RestoreConsoleMode();
            }

            CyCoreResult result;

            Console.CancelKeyPress += OnCancelKeyPress;

            try
            {
                var core = CyCore.Create(config);
                result = core.InvokeAsync(cancellation.Token).GetAwaiter().GetResult();
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Before the collection started
                result = new CyCoreResult(false, 0, 0, Cancelled: true);
            }
            finally
            {
                Console.CancelKeyPress -= OnCancelKeyPress;
                consoleLogProvider?.StopStatus();
            }

            if (result.Cancelled)
            {
                // Closed first, then removed with the output directory
                if (fileLogProvider != null)
                {
                    CyLog.RemoveProvider(fileLogProvider);
                    fileLogProvider.Dispose();
                }

                cleanup.Run();

                CyLog.Notice("Collection cancelled, its output and log file are removed");

                return CyCommandConfiguration.ExitCode.Cancelled;
            }

            if (!result.Completed)
            {
                return CyCommandConfiguration.ExitCode.Error;
            }

            return result.IsSuccess ? CyCommandConfiguration.ExitCode.Success : CyCommandConfiguration.ExitCode.CollectorsFailed;
        }

        // Data sets with file references, they accept "no-file-object"
        private const ICyCoreConfiguration.CollectOption FileObjectDataSets =
            ICyCoreConfiguration.CollectOption.AmCache | ICyCoreConfiguration.CollectOption.ApplicationCompatibilityCache |
            ICyCoreConfiguration.CollectOption.AutoStart | ICyCoreConfiguration.CollectOption.BrowserHistory |
            ICyCoreConfiguration.CollectOption.Driver | ICyCoreConfiguration.CollectOption.EventLog |
            ICyCoreConfiguration.CollectOption.Prefetch | ICyCoreConfiguration.CollectOption.Process |
            ICyCoreConfiguration.CollectOption.Service | ICyCoreConfiguration.CollectOption.UserActivity |
            ICyCoreConfiguration.CollectOption.UsnJournal;

        // Arguments of the options are validated while parsing
        private static bool ValidateOptions(CyCommandCollectOptions options)
        {
            if (!HasAnyCollectOption(options))
            {
                CyLog.Error("Invalid command line. At least one collection option must be specified");
                return false;
            }

            return true;
        }

        // File objects of modules (portable executables), the only ones "--data" applies to
        private static bool HasAnyModuleCollectOption(CyCommandCollectOptions options) =>
            (GetCollectOptions(options) & FileObjectDataSets & ~options.NoFileObjects) != 0;

        private static bool HasAnyCollectOption(CyCommandCollectOptions options) => GetCollectOptions(options) != ICyCoreConfiguration.CollectOption.None;

        private static ICyCoreConfiguration.CollectOption GetCollectOptions(CyCommandCollectOptions options)
        {
            if (options.All)
            {
                return ICyCoreConfiguration.CollectOption.All;
            }

            var optionMappings = new (bool enabled, ICyCoreConfiguration.CollectOption flag)[]
            {
                (options.AmCache, ICyCoreConfiguration.CollectOption.AmCache),
                (options.ApplicationCompatibilityCache, ICyCoreConfiguration.CollectOption.ApplicationCompatibilityCache),
                (options.AutoStart, ICyCoreConfiguration.CollectOption.AutoStart),
                (options.BrowserHistory, ICyCoreConfiguration.CollectOption.BrowserHistory),
                (options.DnsCache, ICyCoreConfiguration.CollectOption.DnsCache),
                (options.Driver, ICyCoreConfiguration.CollectOption.Driver),
                (options.EventLog, ICyCoreConfiguration.CollectOption.EventLog),
                (options.LogonSession, ICyCoreConfiguration.CollectOption.LogonSession),
                (options.NetworkConfiguration, ICyCoreConfiguration.CollectOption.NetworkConfiguration),
                (options.Prefetch, ICyCoreConfiguration.CollectOption.Prefetch),
                (options.Process, ICyCoreConfiguration.CollectOption.Process),
                (options.SecurityConfiguration, ICyCoreConfiguration.CollectOption.SecurityConfiguration),
                (options.Service, ICyCoreConfiguration.CollectOption.Service),
                (options.TcpConnection, ICyCoreConfiguration.CollectOption.TcpConnection),
                (options.UdpConnection, ICyCoreConfiguration.CollectOption.UdpConnection),
                (options.UsbDevice, ICyCoreConfiguration.CollectOption.UsbDevice),
                (options.UserAccount, ICyCoreConfiguration.CollectOption.UserAccount),
                (options.UserActivity, ICyCoreConfiguration.CollectOption.UserActivity),
                (options.UsnJournal, ICyCoreConfiguration.CollectOption.UsnJournal)
            };

            return optionMappings.Where(item => item.enabled).Aggregate(ICyCoreConfiguration.CollectOption.None, (result, item) => result | item.flag);
        }

        /// <returns>The file log provider, null if no log file is used.</returns>
        private static ICyLogProvider? ConfigureLogging(CyCommandCollectOptions options)
        {
            ConfigureLogLevel(options.Log);
            return ConfigureLogFile(options.LogFile);
        }

        private static void ConfigureLogLevel(string[]? logArguments)
        {
            logArguments ??= CyCommandConfiguration.DefaultLogLevel;

            var logLevels = CyLog.LogLevel.None;

            foreach (var level in logArguments)
            {
                logLevels |= level switch
                {
                    CyCommandConfiguration.LogLevel.Information => CyLog.LogLevel.Information,
                    CyCommandConfiguration.LogLevel.Warning => CyLog.LogLevel.Warning,
                    CyCommandConfiguration.LogLevel.Error => CyLog.LogLevel.Error,
                    CyCommandConfiguration.LogLevel.Notice => CyLog.LogLevel.Notice,
                    CyCommandConfiguration.LogLevel.Section => CyLog.LogLevel.Section,
                    CyCommandConfiguration.LogLevel.Debug => CyLog.LogLevel.Debug,
                    _ => throw new ArgumentException($"Invalid log level: {level}", nameof(logArguments))
                };
            }

            CyLog.SetLogLevels(logLevels);
        }

        /// <returns>The file log provider, null if no log file is used or it could not be created.</returns>
        private static ICyLogProvider? ConfigureLogFile(FileInfo? logFile)
        {
            if (logFile?.FullName is not { } fileName || string.IsNullOrWhiteSpace(fileName))
            {
                return null;
            }

            try
            {
                var fileLogProvider = CyLogProviderFile.Create(fileName);
                CyLog.AddProvider(fileLogProvider);
                return fileLogProvider;
            }
            catch (Exception e)
            {
                CyLog.Error($"Creation of log file \"{fileName}\" failed (reason: \"{e.ToMessage()}\")");
                return null;
            }
        }

        private static ICyCoreConfiguration BuildCoreConfiguration(CyCommandCollectOptions options)
        {
            var config = CyCoreConfiguration.Create();

            config.CollectOptions = GetCollectOptions(options);
            ConfigureDataSetArguments(config, options);
            ConfigureDataOptions(config, options.Data);
            ConfigureOutputOptions(config, options);

            return config;
        }

        // Also with --all, e.g. "--all --event-log days=7"
        private static void ConfigureDataSetArguments(ICyCoreConfiguration config, CyCommandCollectOptions options)
        {
            config.NoFileObjects = options.NoFileObjects;
            config.BrowserHistoryDays = options.BrowserHistoryDays;

            if (options.EventLogIncludeMessage)
            {
                config.EventLogArguments |= ICyCoreConfiguration.EventLogArgument.IncludeMessage;
            }

            config.EventLogDays = options.EventLogDays;
            config.PrefetchDays = options.PrefetchDays;

            if (options.TcpConnectionResolveHosts)
            {
                config.TcpConnectionArguments |= ICyCoreConfiguration.ConnectionArgument.ResolveHostNames;
            }

            if (options.UdpConnectionResolveHosts)
            {
                config.UdpConnectionArguments |= ICyCoreConfiguration.ConnectionArgument.ResolveHostNames;
            }

            config.UsnJournalDays = options.UsnJournalDays;
        }

        private static void ConfigureDataOptions(ICyCoreConfiguration config, string[]? dataOptions)
        {
            if (dataOptions is null)
            {
                return;
            }

            foreach (var option in dataOptions)
            {
                config.DataOptions |= option switch
                {
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionExport =>
                        ICyCoreConfiguration.DataOption.PortableExecutableFunctionExport,
                    CyCommandConfiguration.DataOption.IncludePortableExecutableFunctionImport =>
                        ICyCoreConfiguration.DataOption.PortableExecutableFunctionImport,
                    _ => throw new ArgumentException($"Invalid data option: {option}", nameof(dataOptions))
                };
            }
        }

        private static void ConfigureOutputOptions(ICyCoreConfiguration config, CyCommandCollectOptions options)
        {
            if (options.OutputDirectory is not null)
            {
                config.OutputDirectory = options.OutputDirectory.FullName;
            }

            foreach (var format in options.OutputFormat ?? [])
            {
                config.OutputOptions |= format switch
                {
                    CyCommandConfiguration.OutputFormat.Json => ICyCoreConfiguration.OutputOption.Json,
                    CyCommandConfiguration.OutputFormat.JsonSplit => ICyCoreConfiguration.OutputOption.JsonSplit,
                    CyCommandConfiguration.OutputFormat.Sqlite => ICyCoreConfiguration.OutputOption.Sqlite,
                    CyCommandConfiguration.OutputFormat.Compressed => ICyCoreConfiguration.OutputOption.Compressed,
                    _ => throw new ArgumentException($"Invalid output format: {format}")
                };
            }

            // "--output-format compressed" without a format: the default format
            if ((config.OutputOptions & ~ICyCoreConfiguration.OutputOption.Compressed) == ICyCoreConfiguration.OutputOption.None)
            {
                config.OutputOptions |= ICyCoreConfiguration.OutputOption.Sqlite;
            }

            if (options.ProcessPriority is not null)
            {
                config.ProcessPriority = options.ProcessPriority switch
                {
                    CyCommandConfiguration.ProcessPriority.Idle => ProcessPriorityClass.Idle,
                    CyCommandConfiguration.ProcessPriority.Normal => ProcessPriorityClass.Normal,
                    CyCommandConfiguration.ProcessPriority.High => ProcessPriorityClass.High,
                    _ => throw new ArgumentException($"Invalid process priority: {options.ProcessPriority}")
                };
            }
        }
    }
}
