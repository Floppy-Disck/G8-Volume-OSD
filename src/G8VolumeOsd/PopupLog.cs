using System;
using System.Diagnostics;
using System.IO;
using G8VolumeOsd.Interop;

namespace G8VolumeOsd;

/// <summary>
/// Small diagnostic log in %LOCALAPPDATA%\G8VolumeOSD\popup.log, so an unexpected popup can be
/// matched to what caused it. Records the start of each volume burst (not every step of a knob
/// turn), suppressed changes, and device / power / session events. Capped at 256 KB; the
/// previous file is kept as popup.old.log.
/// </summary>
internal static class PopupLog
{
    private const long MaxBytes = 256 * 1024;

    public static bool Enabled { get; set; } = true;

    public static string FilePath => Path.Combine(AppSettings.DataDirectory, "popup.log");

    public static void Write(string message)
    {
        if (!Enabled)
        {
            return;
        }

        try
        {
            Directory.CreateDirectory(AppSettings.DataDirectory);
            var file = new FileInfo(FilePath);
            if (file.Exists && file.Length > MaxBytes)
            {
                File.Move(FilePath, Path.Combine(AppSettings.DataDirectory, "popup.old.log"), overwrite: true);
            }

            File.AppendAllText(FilePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
        }
        catch (Exception)
        {
            // Logging must never take the app down.
        }
    }

    /// <summary>Name of the process that owns the foreground window, for context in the log.</summary>
    public static string ForegroundProcessName()
    {
        try
        {
            IntPtr hwnd = NativeMethods.GetForegroundWindow();
            if (hwnd == IntPtr.Zero)
            {
                return "(none)";
            }

            NativeMethods.GetWindowThreadProcessId(hwnd, out uint pid);
            using Process process = Process.GetProcessById((int)pid);
            return process.ProcessName;
        }
        catch (Exception)
        {
            return "(unknown)";
        }
    }
}
