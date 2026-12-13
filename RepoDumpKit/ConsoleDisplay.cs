namespace RepoDumpKit;

internal static class ConsoleDisplay
{
    public static void WriteBanner()
    {
        WriteLine("  RepoDumpKit", ConsoleColor.Cyan);
        WriteLine("  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━", ConsoleColor.Cyan);
        Console.WriteLine();
    }

    public static void WriteHeading(string title, ConsoleColor color = ConsoleColor.Cyan)
    {
        WriteLine($"  ── {title}", color);
    }

    public static void WriteDetails(params (string Label, object Value)[] details)
    {
        int labelWidth = details.Max(detail => detail.Label.Length) + 1;

        foreach ((string label, object value) in details)
        {
            Console.WriteLine($"  {(label + ":").PadRight(labelWidth)}  {value}");
        }
    }

    public static void WriteStatus(string label, string message, ConsoleColor color = ConsoleColor.Cyan)
    {
        Write($"  {label,-8} ", color);
        Console.WriteLine(message);
    }

    public static void WriteDumpSummary(string outputPath, long outputSizeBytes, DumpWriteStats stats)
    {
        Console.WriteLine();
        WriteHeading("Dump created successfully.", ConsoleColor.Green);
        WriteDetails(
            ("Path", outputPath),
            ("Dump file size", FormattingUtility.FormatByteSize(outputSizeBytes)),
            ("Files written", stats.FilesWritten),
            ("Read errors", stats.ReadErrors));
        Console.WriteLine();

        WriteHeading("Longest included files (up to 5)");
        if (stats.LongestFiles.Count == 0)
        {
            Console.WriteLine("  (none)");
        }
        else
        {
            WriteLine($"  {"Lines",10}  │ Relative path", ConsoleColor.Cyan);
            WriteLine("  ────────────┼─────────────────────────", ConsoleColor.Cyan);

            foreach (DumpedFileLineCount file in stats.LongestFiles)
            {
                Write($"  {file.LineCount,10}", ConsoleColor.Cyan);
                Console.WriteLine($"  │ {file.RelativePath}");
            }
        }

        Console.WriteLine();
    }

    public static void WriteLine(string text, ConsoleColor color)
    {
        Write(text + Environment.NewLine, color);
    }

    public static void Write(string text, ConsoleColor color)
    {
        if (Console.IsOutputRedirected || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR")))
        {
            Console.Write(text);
            return;
        }

        ConsoleColor previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.Write(text);
        }
        finally
        {
            Console.ForegroundColor = previousColor;
        }
    }
}
