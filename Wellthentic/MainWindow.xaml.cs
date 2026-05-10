using System.Windows;
using Wellthentic.Services;

namespace Wellthentic;

public partial class MainWindow : Window
{
    private readonly ForegroundWinEventHook _hook = new();
    private readonly SwitchRateMonitor _monitor = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _hook.ForegroundChanged += OnForegroundChanged;

        if (_hook.TryStart())
            HookStatusText.Text = "Aktywny (SetWinEventHook, EVENT_SYSTEM_FOREGROUND)";
        else
            HookStatusText.Text = "Błąd instalacji hooka (sprawdź uprawnienia / log).";
    }

    private void OnForegroundChanged(object? sender, ForegroundChangedEventArgs e)
    {
        _ = Dispatcher.BeginInvoke(new Action(() =>
        {
            var utc = DateTime.UtcNow;
            var count = _monitor.RegisterSwitch(e.ProcessId, e.ExeFileName, utc, out var alert);
            SwitchCountText.Text = count.ToString();

            var exe = string.IsNullOrEmpty(e.ExeFileName) ? "?" : e.ExeFileName;
            LastProcessText.Text = $"{e.ProcessId} — {exe}";

            if (alert)
            {
                try
                {
                    FocusToast.ShowSwitchingTooOften();
                }
                catch
                {
                    // Toast może się nie powieść przy wyłączonych powiadomieniach — UI nadal działa.
                }
            }
        }));
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _hook.ForegroundChanged -= OnForegroundChanged;
        _hook.Dispose();
    }
}
