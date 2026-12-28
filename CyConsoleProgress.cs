using cysirt.foundation;
using cysirt.kraken.core;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Shows the progress of the collection in the status line of the console, e.g. "4/14 process".
    /// </summary>
    internal sealed class CyConsoleProgress(CyLogProviderConsole consoleLogProvider) : IProgress<CyCoreProgress>
    {
        private const string Cancelling = "cancelling, the output is removed";

        private volatile string _step = string.Empty;
        private volatile bool _cancelling;

        public void Report(CyCoreProgress value)
        {
            // Step of the running collector, otherwise the number of finished collectors
            var step = value.Running != null ? Math.Min(value.Completed + 1, value.Total) : value.Completed;

            _step = $"{step}/{value.Total}";

            consoleLogProvider.SetStatus(_step, _cancelling ? Cancelling : value.Running);
        }

        /// <summary>
        /// Shows the cancel instead of the running collector until the end.
        /// </summary>
        public void ShowCancelling()
        {
            _cancelling = true;

            consoleLogProvider.SetStatus(_step, Cancelling);
        }
    }
}
