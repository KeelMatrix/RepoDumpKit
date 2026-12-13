using System.Text;

namespace RepoDumpKit;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        // UTF-16 lets .NET read directly from the Windows Unicode console.
        Console.InputEncoding = OperatingSystem.IsWindows() && !Console.IsInputRedirected
            ? Encoding.Unicode
            : Encoding.UTF8;

        ConsoleDisplay.WriteBanner();
        string solutionPath = SolutionPathService.GetSolutionPath(args);

        if (string.IsNullOrWhiteSpace(solutionPath) || !Directory.Exists(solutionPath))
        {
            ConsoleDisplay.WriteStatus("Error", "Invalid solution path provided or path does not exist. Exiting.", ConsoleColor.Red);
            return;
        }

        solutionPath = Path.GetFullPath(solutionPath);

        string solutionName = new DirectoryInfo(solutionPath).Name;
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        string outputFileName = Path.Combine(desktopPath, $"{solutionName}-{timestamp}.txt");

        Console.WriteLine();
        ConsoleDisplay.WriteHeading("Repository");
        ConsoleDisplay.WriteDetails(("Repository root", solutionPath), ("Output file", outputFileName));
        Console.WriteLine();

        ConsoleDisplay.WriteHeading("Scan");
        GitIgnoredResult ignoredResult = await GitRepositoryService.GetIgnoredFilesFromGit(solutionPath);
        HashSet<string> trackedGitIgnoreFiles = await GitRepositoryService.GetTrackedGitIgnoreFiles(solutionPath);

        ConsoleDisplay.WriteStatus("Tree", "Building compact directory overview.");
        TreeBuildResult treeResult = DirectoryTreeBuilder.BuildCompactDirectoryTreeOutput(
            solutionPath,
            ignoredResult.IgnoredPaths,
            trackedGitIgnoreFiles);

        ConsoleDisplay.WriteStatus("Files", "Scanning repository files.");
        ScanResult scanResult = RepositoryScanner.ScanRepository(
            solutionPath,
            ignoredResult.IgnoredPaths,
            trackedGitIgnoreFiles);

        Console.WriteLine();
        ConsoleDisplay.WriteDetails(
            ("Included text files", scanResult.IncludedFiles.Count),
            ("Included tracked .gitignore", scanResult.IncludedFiles.Count(x => PathUtility.IsGitIgnorePath(x.RelativePath))),
            ("Git ignored paths reported", ignoredResult.IgnoredPaths.Count),
            ("Other scanner exclusions", scanResult.SkippedItems.Count),
            ("Tree entries written", treeResult.WrittenEntries),
            ("Tree entries compacted", treeResult.OmittedEntries));
        Console.WriteLine();
        ConsoleDisplay.WriteHeading("Writing dump");

        try
        {
            DumpWriteStats writeStats;

            await using (var writer = new StreamWriter(outputFileName, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
            {
                writeStats = await DumpWriter.WriteDump(
                    writer,
                    solutionPath,
                    solutionName,
                    ignoredResult,
                    trackedGitIgnoreFiles,
                    treeResult,
                    scanResult);
            }

            long outputFileSizeBytes = new FileInfo(outputFileName).Length;

            ConsoleDisplay.WriteDumpSummary(outputFileName, outputFileSizeBytes, writeStats);
        }
        catch (Exception ex)
        {
            ConsoleDisplay.WriteStatus("Error", $"Processing failed: {ex.GetType().Name}: {ex.Message}", ConsoleColor.Red);
            Console.WriteLine(ex.StackTrace);
            Console.WriteLine();
        }

        ConsoleDisplay.WriteLine("  Program finished. Press any key to exit.", ConsoleColor.Cyan);
        Console.ReadKey();
    }
}
