using System.IO;

namespace PostSys.Framework.Common;

/// <summary>Хранилище профиля приложения.</summary>
public static class ProfileLocationStorage
{
    static ProfileLocationStorage()
    {
        ProfileRootDir = PathConstants.AppProgramDataPath;
    }

    /// <summary>Путь, куда будет сохраняться конфигурация приложения.</summary>
    public static string ConfigDirPath
    {
        get
        {
            string appCurrentDirectoryPath = PathConstants.AppCurrentDirectoryPath;
            int binIndex = appCurrentDirectoryPath.IndexOf(Path.DirectorySeparatorChar + "bin");

            return binIndex < 0 ? appCurrentDirectoryPath : appCurrentDirectoryPath[..binIndex];
        }
    }

    /// <summary>Корневой путь к корню профиля приложения.</summary>
    public static string ProfileRootDir { get; set; }

    /// <summary>Путь, куда будут сохраняться логи приложения.</summary>
    public static string LogDirPath => Path.Combine(ProfileRootDir, "Logs");

    /// <summary>Имя файла, в котором будет содержаться конфигурация приложения.</summary>
    public static string ConfigFileName => "appsettings.json";

    /// <summary>Путь, где будут храниться конфигурационные файлы.</summary>
    public static string ConfigPath => Path.Combine(ConfigDirPath, ConfigFileName);
}