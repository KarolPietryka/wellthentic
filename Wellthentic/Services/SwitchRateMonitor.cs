using System.Globalization;

namespace Wellthentic.Services;

/// Okno 2 min, próg 8, cooldown 2 min, debounce tego samego .exe ~400 ms (bez nazwy — ten sam PID).
internal sealed class SwitchRateMonitor
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan DebounceSameProcess = TimeSpan.FromMilliseconds(400);

    private readonly Queue<DateTime> _timestamps = new();
    private readonly object _lock = new();

    private DateTime _cooldownUntilUtc = DateTime.MinValue;
    private string _lastDebounceKey = "";
    private DateTime _lastRecordedUtc = DateTime.MinValue;

    public int RegisterSwitch(uint pid, string? exeFileName, DateTime utcNow, out bool alertTriggered)
    {
        alertTriggered = false;

        lock (_lock)
        {
            Prune(utcNow);

            var key = DebounceKey(pid, exeFileName);
            if (key == _lastDebounceKey && utcNow - _lastRecordedUtc < DebounceSameProcess)
                return _timestamps.Count;

            _lastDebounceKey = key;
            _lastRecordedUtc = utcNow;
            _timestamps.Enqueue(utcNow);
            Prune(utcNow);

            var count = _timestamps.Count;
            if (count >= 8 && utcNow >= _cooldownUntilUtc)
            {
                _cooldownUntilUtc = utcNow + Cooldown;
                alertTriggered = true;
            }

            return count;
        }
    }

    public int GetCurrentCount(DateTime utcNow)
    {
        lock (_lock)
        {
            Prune(utcNow);
            return _timestamps.Count;
        }
    }

    private void Prune(DateTime utcNow)
    {
        var cutoff = utcNow - Window;
        while (_timestamps.Count > 0 && _timestamps.Peek() < cutoff)
            _timestamps.Dequeue();
    }

    private static string DebounceKey(uint pid, string? exeFileName)
    {
        if (!string.IsNullOrWhiteSpace(exeFileName))
            return "exe:" + exeFileName.Trim().ToLowerInvariant();

        return "pid:" + pid.ToString(CultureInfo.InvariantCulture);
    }
}
