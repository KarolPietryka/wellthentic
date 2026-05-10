using Wellthentic.Interop;

namespace Wellthentic.Services;

/// WinEventHook EVENT_SYSTEM_FOREGROUND; start z wątku UI.
internal sealed class ForegroundWinEventHook : IDisposable
{
    private readonly NativeMethods.WinEventProc _callback;
    private IntPtr _hook;
    private bool _disposed;

    public event EventHandler<ForegroundChangedEventArgs>? ForegroundChanged;

    public ForegroundWinEventHook()
    {
        _callback = OnWinEvent;
    }

    public bool TryStart()
    {
        if (_hook != IntPtr.Zero)
            return true;

        _hook = NativeMethods.SetWinEventHook(
            NativeMethods.EVENT_SYSTEM_FOREGROUND,
            NativeMethods.EVENT_SYSTEM_FOREGROUND,
            IntPtr.Zero,
            _callback,
            0,
            0,
            NativeMethods.WINEVENT_OUTOFCONTEXT);

        return _hook != IntPtr.Zero;
    }

    public void Stop()
    {
        if (_hook == IntPtr.Zero)
            return;

        _ = NativeMethods.UnhookWinEventHook(_hook);
        _hook = IntPtr.Zero;
    }

    private void OnWinEvent(
        IntPtr hWinEventHook,
        uint eventType,
        IntPtr hwnd,
        int idObject,
        int idChild,
        uint dwEventThread,
        uint dwmsEventTime)
    {
        if (eventType != NativeMethods.EVENT_SYSTEM_FOREGROUND)
            return;

        if (!ForegroundWindowInfo.TryGetPidAndExe(hwnd, out var pid, out var exe))
            return;

#if DEBUG
        System.Diagnostics.Debug.WriteLine($"[Wellthentic] foreground pid={pid} exe={exe ?? "?"}");
#endif

        ForegroundChanged?.Invoke(this, new ForegroundChangedEventArgs(hwnd, pid, exe));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Stop();
        _disposed = true;
    }
}

internal sealed class ForegroundChangedEventArgs : EventArgs
{
    public ForegroundChangedEventArgs(IntPtr hwnd, uint processId, string? exeFileName)
    {
        Hwnd = hwnd;
        ProcessId = processId;
        ExeFileName = exeFileName;
    }

    public IntPtr Hwnd { get; }
    public uint ProcessId { get; }
    public string? ExeFileName { get; }
}
