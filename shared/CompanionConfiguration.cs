// Shared companion configuration pattern: every sample reads named connection
// strings, required service secrets, and output locations here so the code can
// move between computers without source edits. Project config files provide safe
// local defaults, while environment variables supply overrides and secrets.

using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;

public static class CompanionConfiguration
{
    public static string GetRequiredConnectionString(string name)
    {
        string environmentName = "COMPANION_" + NormalizeName(name) + "_CONNECTION_STRING";
        string environmentValue = Environment.GetEnvironmentVariable(environmentName);

        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            return environmentValue;
        }

        ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings[name];
        if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
        {
            throw new ConfigurationErrorsException(
                "Connection string '" + name + "' is missing. Add it to App.config/Web.config " +
                "or set " + environmentName + ".");
        }

        return setting.ConnectionString;
    }

    public static string GetRequiredEnvironmentVariable(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("An environment-variable name is required.", "name");
        }

        string value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ConfigurationErrorsException(
                "Required environment variable '" + name + "' is missing. " +
                "Set it before using this feature.");
        }

        return value;
    }

    private static string NormalizeName(string value)
    {
        return new string(value
            .Select(character => char.IsLetterOrDigit(character) ? char.ToUpperInvariant(character) : '_')
            .ToArray());
    }
}

public static class CompanionPaths
{
    public static string GetOutputFile(string exampleName, string fileName)
    {
        string safeFileName = SanitizeFileName(fileName);
        return Path.Combine(GetOutputDirectory(exampleName), safeFileName);
    }

    public static string GetOutputDirectory(string exampleName)
    {
        string configuredRoot = Environment.GetEnvironmentVariable("COMPANION_OUTPUT_DIR");
        string outputRoot = string.IsNullOrWhiteSpace(configuredRoot)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DesignPatternsUsingCSharp",
                "Output")
            : configuredRoot;

        string directory = Path.Combine(outputRoot, SanitizeFileName(exampleName));
        Directory.CreateDirectory(directory);
        return directory;
    }

    public static void OpenFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("The generated file could not be found.", path);
        }

        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    public static string SanitizeFileName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "output";
        }

        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        string sanitized = new string(value
            .Select(character => invalidCharacters.Contains(character) ? '_' : character)
            .ToArray());

        return sanitized.Trim();
    }
}
