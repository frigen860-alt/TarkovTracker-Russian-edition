using System.IO;
using System.Reflection;

namespace TarkovTracker.Models;

public static class AppInfo
{
    public const string ProductName = "SayserTarkovTracker";
    public const string InterfaceVersion = "2.8.4";

    public const string GitHubOwner = "sayser";
    public const string GitHubRepo = "TarkovTracker";
    public static string GitHubLatestReleaseApiUrl =>
        $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases/latest";
    public static string GitHubReleasesPageUrl =>
        $"https://github.com/{GitHubOwner}/{GitHubRepo}/releases";

    public static string VersionLabel
    {
        get
        {
            Version? version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version == null)
                return InterfaceVersion;

            if (version.Build > 0)
                return $"{version.Major}.{version.Minor}.{version.Build}";

            return $"{version.Major}.{version.Minor}";
        }
    }

    public const string AboutDescription =
        "Неофициальная интерактивная карта Escape from Tarkov. " +
        "Использует игровые скриншоты для отслеживания позиции и подсветки выходов.";

    public const string DataCredit =
        "Данные карт и значки: tarkov.dev.";

    public const string Disclaimer =
        "Не связано с Battlestate Games. Используйте на свой риск.";

    public static string SettingsFilePath
    {
        get
        {
            // Prefer the folder containing the exe so single-file self-extract
            // (temp BaseDirectory) does not lose settings on cache refresh.
            string? processPath = Environment.ProcessPath;
            string? exeDir = string.IsNullOrWhiteSpace(processPath)
                ? null
                : Path.GetDirectoryName(processPath);

            string baseDir = !string.IsNullOrWhiteSpace(exeDir)
                ? exeDir!
                : AppDomain.CurrentDomain.BaseDirectory;
            if (string.IsNullOrWhiteSpace(baseDir))
                baseDir = AppContext.BaseDirectory;
            if (string.IsNullOrWhiteSpace(baseDir))
                baseDir = Environment.CurrentDirectory;
            if (string.IsNullOrWhiteSpace(baseDir))
                baseDir = ".";

            return Path.GetFullPath(Path.Combine(baseDir, "settings.ru.json"));
        }
    }

    public static string PersistentDirectory
    {
        get
        {
            string? directory = Path.GetDirectoryName(SettingsFilePath);
            return string.IsNullOrWhiteSpace(directory) ? "." : directory;
        }
    }

    public static string OverlayConfigDirectory =>
        Path.GetFullPath(Path.Combine(PersistentDirectory, "Config.ru"));
}
