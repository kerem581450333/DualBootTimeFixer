using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

static class Program
{
    private const string KeyPath = @"SYSTEM\CurrentControlSet\Control\TimeZoneInformation";
    private const string ValueName = "RealTimeIsUniversal";

    [STAThread]
    static int Main()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("This tool is intended for Windows only.");
            return 1;
        }

        var commandArgs = Environment.GetCommandLineArgs();
        if (commandArgs.Length < 2)
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
            return 0;
        }

        var command = commandArgs[1].ToLowerInvariant();
        try
        {
            switch (command)
            {
                case "show":
                    ShowCurrentSetting();
                    break;
                case "enable":
                    EnsureAdmin();
                    SetUtcMode(true);
                    break;
                case "disable":
                    EnsureAdmin();
                    SetUtcMode(false);
                    break;
                case "toggle":
                    EnsureAdmin();
                    ToggleUtcMode();
                    break;
                default:
                    Console.WriteLine($"Unknown command: {command}");
                    ShowUsage();
                    return 1;
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Administrator privileges are required to change the Windows registry.");
            return 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 3;
        }

        return 0;
    }

    public static bool GetUtcModeEnabled()
    {
        using var key = Registry.LocalMachine.OpenSubKey(KeyPath, false);
        if (key is null)
        {
            throw new InvalidOperationException("Could not open the registry key for TimeZoneInformation.");
        }

        var value = key.GetValue(ValueName, null);
        return value is int intValue && intValue == 1;
    }

    public static string GetUtcModeDescription()
    {
        using var key = Registry.LocalMachine.OpenSubKey(KeyPath, false);
        if (key is null)
        {
            return "Could not read RTC settings from the registry.";
        }

        var value = key.GetValue(ValueName, null);
        if (value is int intValue)
        {
            return intValue == 1
                ? "Windows is configured to treat the hardware clock as UTC."
                : "Windows is configured to treat the hardware clock as local time.";
        }

        return "Windows uses the local time hardware clock by default.";
    }

    public static void SetUtcMode(bool enable)
    {
        using var key = Registry.LocalMachine.OpenSubKey(KeyPath, true);
        if (key is null)
        {
            throw new InvalidOperationException("Failed to open registry key for writing.");
        }

        if (enable)
        {
            key.SetValue(ValueName, 1, RegistryValueKind.DWord);
        }
        else
        {
            if (key.GetValue(ValueName) != null)
            {
                key.DeleteValue(ValueName);
            }
        }
    }

    public static void ToggleUtcMode()
    {
        if (GetUtcModeEnabled())
        {
            SetUtcMode(false);
        }
        else
        {
            SetUtcMode(true);
        }
    }

    public static void ShowCurrentSetting()
    {
        using var key = Registry.LocalMachine.OpenSubKey(KeyPath, false);
        if (key is null)
        {
            Console.WriteLine("Could not open the registry key for TimeZoneInformation.");
            return;
        }

        var value = key.GetValue(ValueName, null);
        if (value is int intValue)
        {
            Console.WriteLine($"{ValueName} = {intValue}");
            Console.WriteLine(GetUtcModeDescription());
        }
        else
        {
            Console.WriteLine($"{ValueName} is not present in the registry.");
            Console.WriteLine(GetUtcModeDescription());
        }
    }

    public static void SetTimeZone(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            throw new ArgumentException("Time zone ID cannot be empty.", nameof(timeZoneId));
        }

        var sanitized = timeZoneId.Replace("\"", string.Empty);
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "tzutil",
            Arguments = "/s \"" + sanitized + "\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        }) ?? throw new InvalidOperationException("Failed to launch tzutil.");

        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            var error = process.StandardError.ReadToEnd().Trim();
            throw new InvalidOperationException($"tzutil failed with exit code {process.ExitCode}: {error}");
        }
    }

    public static void EnsureAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
        {
            throw new UnauthorizedAccessException("Administrator privileges are required.");
        }
    }

    private static void ShowUsage()
    {
        Console.WriteLine("DualBootTimeFixer - Fix the Windows UTC/RTC dual boot bug");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  DualBootTimeFixer show     - display the current RTC/UTC registry setting");
        Console.WriteLine("  DualBootTimeFixer enable   - configure Windows to use UTC for the hardware clock");
        Console.WriteLine("  DualBootTimeFixer disable  - configure Windows to use local time for the hardware clock");
        Console.WriteLine("  DualBootTimeFixer toggle   - switch between UTC and local time mode");
        Console.WriteLine("  DualBootTimeFixer          - open the GUI");
    }
}
