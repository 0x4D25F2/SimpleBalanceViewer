using Microsoft.Win32;

namespace SimpleBalanceView.Services;

internal static class AutoStartManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "SimpleBalanceViewer";

    public static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
            var value = key?.GetValue(ValueName) as string;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var exe = Environment.ProcessPath;
            return exe is null || value.Contains(exe, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static void Enable()
    {
        var exe = Environment.ProcessPath;

        if (string.IsNullOrWhiteSpace(exe))
        {
            throw new InvalidOperationException("无法确定程序路径");
        }

        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, true)
            ?? throw new InvalidOperationException("无法打开注册表启动项");

        key.SetValue(ValueName, $"\"{exe}\" --startup", RegistryValueKind.String);
    }

    public static void Disable()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
        key?.DeleteValue(ValueName, false);
    }
}
