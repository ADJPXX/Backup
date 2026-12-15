using System.Diagnostics;
using Microsoft.Win32;

namespace Backup.Services;

public static class KeyboardService
{
    public static void DisableLanguageShortcut()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"Keyboard Layout\Toggle");

            key.SetValue("Hotkey", "3", RegistryValueKind.String);
            key.SetValue("Language Hotkey", "3", RegistryValueKind.String);
            key.SetValue("Layout Hotkey", "3", RegistryValueKind.String);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"DisableLanguageShortcut()\": {ex.Message}");
        }
    }


    private static bool IsAbntEnabled()
    {
        var process = Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "(Get-WinUserLanguageList).InputMethodTips -contains '0416:00000416'",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
        });

        var output = process.StandardOutput.ReadToEnd();

        var isAbntEnabled = output.Trim();

        bool.TryParse(isAbntEnabled, out var result);

        process?.WaitForExit();

        return result;
    }


    private static bool IsAbnt2Enabled()
    {
        var process = Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "(Get-WinUserLanguageList).InputMethodTips -contains '0416:00010416'",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
        });

        var output = process.StandardOutput.ReadToEnd();

        var isAbntEnabled = output.Trim();

        bool.TryParse(isAbntEnabled, out var result);

        process?.WaitForExit();

        return result;
    }


    public static void DisableAbnt()
    {
        if (!IsAbntEnabled() && !IsAbnt2Enabled())
        {
            return;
        }

        var process = Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "$list = Get-WinUserLanguageList; $list | ForEach-Object { $_.InputMethodTips.Remove('0416:00000416') }; Set-WinUserLanguageList -LanguageList $list -Force",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
        });

        process?.WaitForExit();
    }
}