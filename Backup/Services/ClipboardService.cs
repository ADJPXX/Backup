using Microsoft.Win32;

namespace Backup.Services;

public static class ClipboardService
{
    private const string RegistryPath = @"Software\Microsoft\Clipboard";

    private const string ValueName = "EnableClipboardHistory";

    private static bool IsClipboardHistoryEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RegistryPath);

        return key?.GetValue(ValueName) is int value && value == 1;
    }


    public static void EnableClipboardHistory()
    {
        if (IsClipboardHistoryEnabled())
        {
            return;
        }

        using var key = Registry.CurrentUser.CreateSubKey(RegistryPath);

        key.SetValue(ValueName, 1, RegistryValueKind.DWord);
    }
}