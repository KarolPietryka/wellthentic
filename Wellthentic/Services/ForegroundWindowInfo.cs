using System.IO;
using System.Text;
using Wellthentic.Interop;

namespace Wellthentic.Services;

/// Pobiera PID i nazwę pliku .exe (bez tytułu okna).
internal static class ForegroundWindowInfo
{
    public static bool TryGetPidAndExe(IntPtr hwnd, out uint pid, out string? exeFileName)
    {
        pid = 0;
        exeFileName = null;

        if (hwnd == IntPtr.Zero)
            return false;

        _ = NativeMethods.GetWindowThreadProcessId(hwnd, out pid);
        if (pid == 0)
            return false;

        exeFileName = TryGetExePath(pid);
        return true;
    }

    private static string? TryGetExePath(uint pid)
    {
        var handle = NativeMethods.OpenProcess(NativeMethods.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
        if (handle == IntPtr.Zero)
            return null;

        try
        {
            var buffer = new StringBuilder(1024);
            int size = buffer.Capacity;
            if (!NativeMethods.QueryFullProcessImageName(handle, 0, buffer, ref size))
                return null;

            var full = buffer.ToString();
            return Path.GetFileName(full);
        }
        finally
        {
            _ = NativeMethods.CloseHandle(handle);
        }
    }
}
