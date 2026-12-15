namespace Backup.Models;

public static class Config
{
    public static ConfigDto Configs { get; private set; } = new();

    public static bool Initialized { get; set; } = false;

    public static void Initialize(ConfigDto configDto)
    {
        Configs = configDto;
        Initialized = true;
    }
}


public class ConfigDto
{
    public List<string> Apps { get; init; } = [];

    public List<TaskConfig> Tasks { get; init; } = [];

    public List<string> BackupFolders { get; init; } = [];

    public List<string> CloudBackupFolders { get; init; } = [];
    
    public string CloudBackupPath { get; init; } = string.Empty;

    public List<string> ExcludedFolders { get; init; } = [];

    public List<string> FoldersToCreate { get; init; } = [];

    public List<string> Links { get; init; } = [];
}