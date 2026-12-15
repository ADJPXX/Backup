using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Backup.Services;

public static class ExplorerService
{
    [DllImport("user32.dll")]
    private static extern nint GetShellWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(nint window, out uint processId);

    public static async Task RestartAsync()
    {
        var shellWindow = GetShellWindow();

        if (shellWindow != 0)
        {
            if (GetWindowThreadProcessId(shellWindow, out var processId) == 0)
            {
                Console.WriteLine("NÃO FOI POSSÍVEL IDENTIFICAR O PROCESSO DO EXPLORADOR");
            }

            using var explorer = Process.GetProcessById((int)processId);

            explorer.Kill();

            await explorer.WaitForExitAsync();
        }

        for (var attempt = 0; attempt < 10; attempt++)
        {
            if (GetShellWindow() != 0)
            {
                return;
            }

            await Task.Delay(500);
        }

        if (GetShellWindow() == 0)
        {
            var windowsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            
            using var explorer = Process.Start(Path.Combine(windowsFolder, "explorer.exe"));
        }
    }
}