using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace Core;

public class FileFinder
{
    private static readonly ILogger Logger = new LoggerFactory().CreateLogger<FileFinder>();
    public static string? FindFile(string pattern, string path)
    {
        try
        {
            if (!Directory.Exists(path))
            {
                Logger.LogWarning("{Path} is not accessible", path);
                return null;
            }

            var regex = new Regex(pattern, RegexOptions.IgnoreCase);

            Logger.LogInformation("Searching for file matching pattern: {Pattern} in {Path}", pattern, path);

            return Directory
                .EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .FirstOrDefault(f => regex.IsMatch(Path.GetFileName(f)));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to search for file matching pattern: {Pattern} in {Path}", pattern, path);
            return null;
        }
    }
}