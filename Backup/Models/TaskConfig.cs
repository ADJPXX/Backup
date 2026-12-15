namespace Backup.Models;

public class TaskConfig
{
    public string Name { get; init; } = "";
    
    public string ExecutablePath { get; init; } = "";

    public int Delay { get; set; }
}