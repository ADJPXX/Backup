using Backup.Services;

namespace Backup;

public static class Program
{
    public static async Task Main(string[] args)
    {
        if (!InitializerService.IsAdmin())
        {
            InitializerService.ElevateToAdmin();
            return;
        }

        var rescuedFolders = await RegeditService.RescueFoldersFromOneDriveAsync();

        await Task.Delay(1500);

        if(rescuedFolders)
        {
            WingetService.UninstallOneDrive();

            await Task.Delay(1500);
        }

        InitializerService.ReadJson();

        InitializerService.CheckLogFile();

        var taskPathExists = SchedulerService.CheckTasks();

        if (!taskPathExists)
        {
            await MenuService.MenuTasksAsync();
        }

        KeyboardService.DisableLanguageShortcut();

        KeyboardService.DisableAbnt();

        PowerPlanService.SetPlan();

        PowerPlanService.SetMonitorTimeout();

        PowerPlanService.SetSleepTimeout();

        RegeditService.EnableClipboardHistory();
        
        DriveService.DevDriveExists();

        await MenuService.MenuAsync();
    }
}