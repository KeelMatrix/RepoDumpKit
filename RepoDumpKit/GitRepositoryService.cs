using System.Diagnostics;
using System.Text;

namespace RepoDumpKit;

internal static class GitRepositoryService
{
    public static async Task<GitIgnoredResult> GetIgnoredFilesFromGit(string solutionPath)
    {
        var ignoredItems = new HashSet<string>(AppSettings.PathComparer);

        var processStartInfo = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = AppSettings.PreservedGitIgnoredCommand,
            WorkingDirectory = solutionPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        ConsoleDisplay.WriteStatus("Git", "Checking ignored paths.");

        ProcessCapture result = await ProcessRunner.RunProcess(processStartInfo);

        foreach (string line in PathUtility.ReadOutputLines(result.Output))
        {
            string normalizedPath = PathUtility.NormalizeGitPath(line);

            if (!string.IsNullOrWhiteSpace(normalizedPath))
            {
                ignoredItems.Add(normalizedPath);
            }
        }

        bool noIgnoredPathsExit = result.ExitCode == 1 && ignoredItems.Count == 0;
        bool successfulEnough = result.ExitCode == 0 || noIgnoredPathsExit || ignoredItems.Count > 0;

        if (successfulEnough)
        {
            ConsoleDisplay.WriteStatus("Git", $"Found {ignoredItems.Count} ignored paths.");
        }
        else
        {
            ConsoleDisplay.WriteStatus("Warning", $"Git command exited with error code {FormattingUtility.FormatExitCode(result.ExitCode)}.", ConsoleColor.Yellow);

            if (!string.IsNullOrWhiteSpace(result.ErrorOutput))
            {
                ConsoleDisplay.WriteStatus("Git", $"Error output: {result.ErrorOutput.Trim()}", ConsoleColor.Yellow);
            }

            ConsoleDisplay.WriteStatus("Warning", "Ignored files could not be determined reliably.", ConsoleColor.Yellow);
        }

        return new GitIgnoredResult(ignoredItems, result.ExitCode, result.ErrorOutput);
    }

    public static async Task<HashSet<string>> GetTrackedGitIgnoreFiles(string solutionPath)
    {
        var trackedGitIgnoreFiles = new HashSet<string>(AppSettings.PathComparer);

        var processStartInfo = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = "/d /c \"git ls-files\"",
            WorkingDirectory = solutionPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        ProcessCapture result = await ProcessRunner.RunProcess(processStartInfo);

        if (result.ExitCode != 0)
        {
            ConsoleDisplay.WriteStatus("Warning", "Tracked .gitignore files could not be determined. Non-ignored .gitignore files will still be included.", ConsoleColor.Yellow);
            return trackedGitIgnoreFiles;
        }

        foreach (string line in PathUtility.ReadOutputLines(result.Output))
        {
            string normalizedPath = PathUtility.NormalizeGitPath(line);

            if (PathUtility.IsGitIgnorePath(normalizedPath))
            {
                trackedGitIgnoreFiles.Add(normalizedPath);
            }
        }

        ConsoleDisplay.WriteStatus("Git", $"Found {trackedGitIgnoreFiles.Count} tracked .gitignore files.");
        return trackedGitIgnoreFiles;
    }
}
