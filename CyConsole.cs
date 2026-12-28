using System.CommandLine;
using System.Globalization;
using System.Text;

using cysirt.foundation;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Entry point of the console application.
    /// </summary>
    internal static class CyConsole
    {
        /// <summary>
        /// Console log provider, also shows the status line during the collection.
        /// </summary>
        internal static CyLogProviderConsole? ConsoleLogProvider { get; private set; }

        /// <returns>The exit code (see <see cref="CyCommandConfiguration.ExitCode"/>).</returns>
        [STAThread]
        private static async Task<int> Main(string[] args)
        {
            try
            {
                PrepareEnvironment();

                var rootCommand = new CyCommandBuilder()
                    .AddGlobalOptions()
                    .AddCollectOptions()
                    .Build();

                // Ctrl+C is handled by the collection: its own handling would end the process after 2 seconds
                return await rootCommand.Parse(args).InvokeAsync(new InvocationConfiguration { ProcessTerminationTimeout = null });
            }
            catch (Exception e)
            {
                CyLog.Error($"Application failed (reason: \"{e.ToMessage()}\")");
                return CyCommandConfiguration.ExitCode.Error;
            }
            finally
            {
                CyLog.Shutdown();
                CyConsoleTerminal.RestoreConsoleMode();
            }
        }

        /// <summary>
        /// Sets the culture and the console encoding and adds the console log provider.
        /// </summary>
        internal static void PrepareEnvironment()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            // Block and frame characters of the banner, non-ASCII text in log entries
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (Exception)
            {
                // Keep the default encoding (e.g. no console attached)
            }

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            ConsoleLogProvider = CyLogProviderConsole.Create(
                spinnerColor: CyConsoleBanner.TitleColor, textColor: CyConsoleBanner.TitleColor, backgroundColor: CyConsoleBanner.FrameColor);
            CyLog.AddProvider(ConsoleLogProvider);
        }

        /// <summary>
        /// Shows the banner on the console and writes it to the log file.
        /// </summary>
        /// <param name="fileLogProvider">Null if there is no log file.</param>
        internal static void EmitHeader(ICyLogProvider? fileLogProvider)
        {
            CyConsoleBanner.Emit(fileLogProvider);
            CyLog.Section();
        }
    }
}
