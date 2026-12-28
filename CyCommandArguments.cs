using System.CommandLine;
using System.CommandLine.Parsing;
using System.Globalization;

namespace cysirt.kraken.console
{
    /// <summary>
    /// An argument of a data set option: a flag (e.g. "include-message") or a parameter with a value (e.g. "days=7").
    /// </summary>
    /// <param name="ValueName">Name of the value in the help; null for a flag.</param>
    /// <param name="ValidateValue">Returns null if the value is valid, otherwise what is wrong.</param>
    internal sealed record CyCommandArgument(string Name, string? ValueName, string Description, Func<string, string?>? ValidateValue = null)
    {
        /// <summary>100 years.</summary>
        public const int MaximumDays = 36500;

        public bool IsParameter => ValueName != null;

        /// <summary>Usage in the help, e.g. "days=&lt;days&gt;".</summary>
        public string Usage => IsParameter ? $"{Name}=<{ValueName}>" : Name;

        public static CyCommandArgument Flag(string name, string description) => new(name, null, description);

        /// <summary>"no-file-object", the same for all data sets with file references.</summary>
        public static CyCommandArgument NoFileObject() =>
            Flag(CyCommandConfiguration.Argument.NoFileObject, "without the file data (hashes, signature) of the referenced files, their paths stay");

        /// <summary>"days=&lt;days&gt;", a whole number of days from 1 to <see cref="MaximumDays"/>.</summary>
        public static CyCommandArgument Days(string description) => new(CyCommandConfiguration.Argument.Days, "days", description, value =>
            int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var days) && days is >= 1 and <= MaximumDays
                ? null
                : $"must be a whole number of days from 1 to {MaximumDays}");
    }

    /// <summary>
    /// The arguments given to a data set option (validated while parsing).
    /// </summary>
    internal sealed class CyCommandArgumentValues
    {
        private readonly HashSet<string> _flags = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _parameters = new(StringComparer.OrdinalIgnoreCase);

        public bool Has(string flag) => _flags.Contains(flag);

        /// <summary>The value of a parameter as number; null if not given.</summary>
        public int? GetInt(string name) =>
            _parameters.TryGetValue(name, out var value) && int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;

        public static CyCommandArgumentValues Parse(IEnumerable<string>? tokens)
        {
            var values = new CyCommandArgumentValues();

            foreach (var token in tokens ?? [])
            {
                var (name, value) = CyCommandOptions.Split(token);

                if (value == null)
                {
                    values._flags.Add(name);
                }
                else
                {
                    values._parameters[name] = value;
                }
            }

            return values;
        }
    }

    /// <summary>
    /// Options with the same rules for all data sets: arguments are case-insensitive, unknown, repeated or invalid
    /// arguments are errors while parsing.
    /// </summary>
    internal static class CyCommandOptions
    {
        /// <summary>
        /// Creates the option of a data set with arguments, e.g. "--event-log include-message days=7".
        /// </summary>
        /// <param name="description">Help text, the arguments are appended.</param>
        public static Option<string[]> CreateDataSetOption(string name, string description, params CyCommandArgument[] arguments)
        {
            var option = new Option<string[]>(name)
            {
                Description = $"{description} Arguments: {string.Join("; ", arguments.Select(argument => $"\"{argument.Usage}\" {argument.Description}"))}.",
                Arity = ArgumentArity.ZeroOrMore,
                AllowMultipleArgumentsPerToken = true,
                HelpName = string.Join("|", arguments.Select(argument => argument.Usage))
            };

            option.Validators.Add(result => Validate(result, name, arguments));
            option.CompletionSources.Add(arguments.Select(argument => argument.IsParameter ? argument.Name + "=" : argument.Name).ToArray());

            return option;
        }

        /// <summary>
        /// Accepts only the given values, case-insensitive (unlike AcceptOnlyFromAmong).
        /// </summary>
        public static void AcceptOnly(Option option, params string[] values)
        {
            option.Validators.Add(result =>
            {
                foreach (var token in result.Tokens)
                {
                    if (!values.Contains(token.Value, StringComparer.OrdinalIgnoreCase))
                    {
                        result.AddError($"Argument \"{token.Value}\" of {option.Name} is not supported (allowed: {string.Join(", ", values.Select(value => $"\"{value}\""))})");
                    }
                }
            });

            option.CompletionSources.Add(values);
        }

        /// <summary>
        /// The defined spelling of an accepted value, e.g. "compressed" for "Compressed".
        /// </summary>
        public static string Normalize(string value, params string[] values) =>
            values.FirstOrDefault(defined => defined.Equals(value, StringComparison.OrdinalIgnoreCase)) ?? value;

        /// <summary>
        /// Splits an argument at the first "="; the value is null for a flag.
        /// </summary>
        public static (string Name, string? Value) Split(string token)
        {
            var separator = token.IndexOf('=');

            return separator < 0 ? (token.Trim(), null) : (token[..separator].Trim(), token[(separator + 1)..].Trim());
        }

        private static void Validate(OptionResult result, string optionName, IReadOnlyList<CyCommandArgument> arguments)
        {
            var allowed = string.Join(", ", arguments.Select(argument => $"\"{argument.Usage}\""));
            var given = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var token in result.Tokens)
            {
                var (name, value) = Split(token.Value);
                var argument = arguments.FirstOrDefault(definition => definition.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (argument == null)
                {
                    result.AddError($"Argument \"{token.Value}\" of {optionName} is not supported (allowed: {allowed})");
                }
                else if (!given.Add(argument.Name))
                {
                    result.AddError($"Argument \"{argument.Name}\" of {optionName} is given more than once");
                }
                else if (!argument.IsParameter && value != null)
                {
                    result.AddError($"Argument \"{argument.Name}\" of {optionName} takes no value (given: \"{token.Value}\")");
                }
                else if (argument.IsParameter && string.IsNullOrEmpty(value))
                {
                    result.AddError($"Argument \"{argument.Name}\" of {optionName} needs a value: {argument.Usage}");
                }
                else if (argument.IsParameter && argument.ValidateValue?.Invoke(value!) is { } problem)
                {
                    result.AddError($"Argument \"{token.Value}\" of {optionName}: {argument.Name} {problem}");
                }
            }
        }
    }
}
