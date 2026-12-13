namespace RepoDumpKit;

internal static class SolutionPathService
{
    public static string GetSolutionPath(string[] args)
    {
        string configFilePath = Path.Combine(AppContext.BaseDirectory, AppSettings.ConfigFileName);

        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            string argumentPath = NormalizeEnteredPath(args[0]);

            if (!Directory.Exists(argumentPath))
            {
                ConsoleDisplay.WriteStatus("Error", $"Command-line path is invalid: {argumentPath}", ConsoleColor.Red);
                return string.Empty;
            }

            SavePath(configFilePath, argumentPath);
            return argumentPath;
        }

        IReadOnlyList<string> savedPaths = ReadSavedPaths(configFilePath);

        if (savedPaths.Count > 0)
        {
            ConsoleDisplay.WriteHeading("Recent paths:");

            for (int index = 0; index < savedPaths.Count; index++)
            {
                ConsoleDisplay.Write($"  {index + 1,2}. ", ConsoleColor.Cyan);
                Console.WriteLine(savedPaths[index]);
            }

            ConsoleDisplay.Write("  Choose a number, press Enter for 1, or paste a new path: ", ConsoleColor.Cyan);

            while (true)
            {
                string typed = (Console.ReadLine() ?? string.Empty).Trim();
                string selectedPath;

                if (string.IsNullOrWhiteSpace(typed))
                {
                    selectedPath = savedPaths[0];
                }
                else if (TryGetSavedPathByNumber(typed, savedPaths, out string? savedPath))
                {
                    selectedPath = savedPath;
                }
                else
                {
                    selectedPath = NormalizeEnteredPath(typed);
                }

                if (Directory.Exists(selectedPath))
                {
                    SavePath(configFilePath, selectedPath);
                    return selectedPath;
                }

                ConsoleDisplay.Write("  Invalid path. Choose a listed number or enter a valid full path: ", ConsoleColor.Yellow);
            }
        }

        while (true)
        {
            ConsoleDisplay.WriteLine("  Enter the full path to the solution or repository folder:", ConsoleColor.Cyan);
            string candidate = NormalizeEnteredPath(Console.ReadLine() ?? string.Empty);

            if (!string.IsNullOrWhiteSpace(candidate) && Directory.Exists(candidate))
            {
                SavePath(configFilePath, candidate);
                return candidate;
            }

            ConsoleDisplay.WriteStatus("Warning", "Invalid path or path does not exist. Please try again.", ConsoleColor.Yellow);
        }
    }

    private static string NormalizeEnteredPath(string input)
    {
        string path = input.Trim();
        return path.Length >= 2 && path[0] == '"' && path[^1] == '"' ? path[1..^1] : path;
    }

    private static IReadOnlyList<string> ReadSavedPaths(string configFilePath)
    {
        if (!File.Exists(configFilePath))
        {
            return [];
        }

        try
        {
            string[] storedPaths = File.ReadAllLines(configFilePath);
            List<string> validPaths = [];
            HashSet<string> seenPaths = new(AppSettings.PathComparer);

            foreach (string storedPath in storedPaths)
            {
                string path = storedPath.Trim();

                if (string.IsNullOrWhiteSpace(path) || !seenPaths.Add(path))
                {
                    continue;
                }

                if (Directory.Exists(path))
                {
                    validPaths.Add(path);

                    if (validPaths.Count == AppSettings.MaxSavedSolutionPaths)
                    {
                        break;
                    }
                }
                else
                {
                    ConsoleDisplay.WriteStatus("Warning", $"Stored path '{path}' not found or is invalid.", ConsoleColor.Yellow);
                }
            }

            return validPaths;
        }
        catch (Exception ex)
        {
            ConsoleDisplay.WriteStatus("Warning", $"Error reading config file: {ex.GetType().Name}: {ex.Message}", ConsoleColor.Yellow);
            return [];
        }
    }

    private static bool TryGetSavedPathByNumber(string input, IReadOnlyList<string> savedPaths, out string? savedPath)
    {
        savedPath = null;

        if (!int.TryParse(input, out int selectedNumber))
        {
            return false;
        }

        if (selectedNumber < 1 || selectedNumber > savedPaths.Count)
        {
            return false;
        }

        savedPath = savedPaths[selectedNumber - 1];
        return true;
    }

    private static void SavePath(string configFilePath, string path)
    {
        try
        {
            string fullPath = Path.GetFullPath(path.Trim());
            List<string> savedPaths = ReadSavedPaths(configFilePath)
                .Where(savedPath => !string.Equals(savedPath, fullPath, AppSettings.PathComparison))
                .Prepend(fullPath)
                .Take(AppSettings.MaxSavedSolutionPaths)
                .ToList();

            File.WriteAllLines(configFilePath, savedPaths);
            ConsoleDisplay.WriteStatus("History", $"Path saved to {configFilePath}");
        }
        catch (Exception ex)
        {
            ConsoleDisplay.WriteStatus("Warning", $"Error saving path to config file: {ex.GetType().Name}: {ex.Message}", ConsoleColor.Yellow);
        }
    }
}
