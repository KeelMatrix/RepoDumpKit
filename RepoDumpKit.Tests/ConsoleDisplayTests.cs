namespace RepoDumpKit.Tests;

public sealed class ConsoleDisplayTests
{
    [Fact]
    public void WriteDumpSummary_AlignsLineCountsAndLeavesBlankLinesAroundTable()
    {
        var stats = new DumpWriteStats(2, 0, [new("src/Файл.cs", 1200), new("README.md", 4)]);
        using var output = new StringWriter();
        TextWriter originalOutput = Console.Out;
        try
        {
            Console.SetOut(output);
            ConsoleDisplay.WriteDumpSummary("dump.txt", 1024, stats);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        string[] lines = output.ToString().Split(Environment.NewLine);
        int errorLine = Array.FindIndex(lines, line => line.Contains("Read errors:"));
        Assert.Equal(string.Empty, lines[errorLine + 1]);
        Assert.Equal("  ── Longest included files (up to 5)", lines[errorLine + 2]);
        Assert.Equal("       Lines  │ Relative path", lines[errorLine + 3]);
        Assert.Equal("        1200  │ src/Файл.cs", lines[errorLine + 5]);
        Assert.Equal("           4  │ README.md", lines[errorLine + 6]);
        Assert.EndsWith(Environment.NewLine + Environment.NewLine, output.ToString());
    }
}
