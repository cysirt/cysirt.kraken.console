using System.Text;

using cysirt.foundation;

namespace cysirt.kraken.console
{
    /// <summary>
    /// Application banner: in color on the console, plain text in the log file.
    /// </summary>
    internal static class CyConsoleBanner
    {
        // Seven pixel rows (two per line, the first half line empty), so the middle lines are exactly centered
        private static readonly string[] Logo =
        [
            "▄▄   ▄▄  ▄▄▄▄▄▄    ▄▄▄▄▄   ▄▄   ▄▄  ▄▄▄▄▄▄▄  ▄▄    ▄▄",
            "██ ▄█▀   ██   ██  ██   ██  ██ ▄█▀   ██       ███▄  ██",
            "██▀█▄    ██▀██▀   ██▀▀▀██  ██▀█▄    ██▀▀▀▀   ██ ▀█▄██",
            "██  ▀█▄  ██  ▀█▄  ██   ██  ██  ▀█▄  ██▄▄▄▄▄  ██   ▀██"
        ];

        // Inner width of the frame, odd like the logo (53) and the subtitle (23) to center them exactly
        private const int Width = 63;

        private static readonly Rgb LogoStart = new(110, 200, 255);
        private static readonly Rgb LogoEnd = new(25, 60, 170);
        private static readonly Rgb Frame = new(51, 80, 122);
        private static readonly Rgb Title = new(242, 242, 242);
        private static readonly Rgb Version = new(242, 242, 242);
        private static readonly Rgb Subtitle = new(168, 168, 168);
        private static readonly Rgb Link = new(242, 242, 242);

        private readonly record struct Rgb(byte R, byte G, byte B);

        // Fallback: console color if true color is not available
        private readonly record struct Segment(string Text, Rgb Color, ConsoleColor Fallback);

        /// <summary>
        /// Color of the frame, dark blue on consoles without true color.
        /// </summary>
        public static CyConsoleColor FrameColor => new(Frame.R, Frame.G, Frame.B, ConsoleColor.DarkBlue);

        /// <summary>
        /// Color of the title (white).
        /// </summary>
        public static CyConsoleColor TitleColor => new(Title.R, Title.G, Title.B, ConsoleColor.White);

        /// <summary>
        /// Shows the banner (if notice entries are enabled) and writes it to the log file.
        /// </summary>
        /// <param name="fileLogProvider">Null if there is no log file.</param>
        public static void Emit(ICyLogProvider? fileLogProvider)
        {
            if (!CyLog.IsEnabled(CyLog.LogLevel.Notice))
            {
                return;
            }

            var lines = Build();

            Write(lines);

            if (fileLogProvider != null)
            {
                var timestamp = DateTimeOffset.UtcNow;

                foreach (var line in lines)
                {
                    fileLogProvider.Log(timestamp, CyLog.LogLevel.Notice, null, ToText(line));
                }
            }
        }

        private static List<Segment[]> Build()
        {
            var version = typeof(CyConsoleBanner).Assembly.GetName().Version;
            var versionText = version != null ? $" {version.Major}.{version.Minor}.{version.Build}" : string.Empty;

            var logoWidth = Logo.Max(row => row.Length);
            var indent = Indent(logoWidth);

            var lines = new List<Segment[]>
            {
                ([FrameSegment($"╭{new string('─', Width)}╮")]),
                Framed([])
            };

            foreach (var row in Logo)
            {
                lines.Add(Framed([Space(indent), .. Gradient(row.PadRight(logoWidth))]));
            }

            lines.Add(Framed([]));
            lines.Add([FrameSegment($"├{new string('─', Width)}┤")]);
            lines.Add(Centered([new("CYSIRT Kraken", Title, ConsoleColor.White), new(versionText, Version, ConsoleColor.Gray)]));
            lines.Add(Centered([new("forensic data collector", Subtitle, ConsoleColor.Gray)]));
            lines.Add(Centered([new("https://cysirt.com", Link, ConsoleColor.DarkGray)]));
            lines.Add([FrameSegment($"╰{new string('─', Width)}╯")]);

            return lines;
        }

        // Colored by column, from LogoStart (left) to LogoEnd (right)
        private static IEnumerable<Segment> Gradient(string row)
        {
            for (int i = 0; i < row.Length; i++)
            {
                var t = (double)i / (row.Length - 1);

                var color = new Rgb(
                    (byte)Math.Round(LogoStart.R + (LogoEnd.R - LogoStart.R) * t),
                    (byte)Math.Round(LogoStart.G + (LogoEnd.G - LogoStart.G) * t),
                    (byte)Math.Round(LogoStart.B + (LogoEnd.B - LogoStart.B) * t));

                yield return new Segment(row[i].ToString(), color, t < 0.5 ? ConsoleColor.Cyan : ConsoleColor.Blue);
            }
        }

        private static Segment[] Framed(Segment[] content)
        {
            var length = content.Sum(segment => segment.Text.Length);

            return [FrameSegment("│"), .. content, Space(Width - length), FrameSegment("│")];
        }

        private static Segment[] Centered(Segment[] content)
        {
            var length = content.Sum(segment => segment.Text.Length);

            return Framed([Space(Indent(length)), .. content]);
        }

        // An odd remaining space puts the extra column on the left: the content leans right instead of left
        private static int Indent(int length) => (Width - length + 1) / 2;

        private static Segment FrameSegment(string text) => new(text, Frame, ConsoleColor.DarkGray);

        private static Segment Space(int count) => new(new string(' ', Math.Max(0, count)), Frame, ConsoleColor.DarkGray);

        private static string ToText(Segment[] line) => string.Concat(line.Select(segment => segment.Text));

        private static void Write(List<Segment[]> lines)
        {
            Console.WriteLine();

            if (Console.IsOutputRedirected)
            {
                foreach (var line in lines)
                {
                    Console.WriteLine(ToText(line));
                }

                return;
            }

            if (CyConsoleTerminal.TryEnableVirtualTerminal())
            {
                foreach (var line in lines)
                {
                    var builder = new StringBuilder();

                    foreach (var segment in line)
                    {
                        builder.Append($"\u001b[38;2;{segment.Color.R};{segment.Color.G};{segment.Color.B}m").Append(segment.Text);
                    }

                    Console.WriteLine(builder.Append("\u001b[0m").ToString());
                }

                return;
            }

            var original = Console.ForegroundColor;

            try
            {
                foreach (var line in lines)
                {
                    foreach (var segment in line)
                    {
                        Console.ForegroundColor = segment.Fallback;
                        Console.Write(segment.Text);
                    }

                    Console.WriteLine();
                }
            }
            finally
            {
                Console.ForegroundColor = original;
            }
        }
    }
}
