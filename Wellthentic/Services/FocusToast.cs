using Microsoft.Toolkit.Uwp.Notifications;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace Wellthentic.Services;

/// Toast Win10/11 (Microsoft.Toolkit.Uwp.Notifications), bez własnej ikony.
/// Show() z ToastContentBuilder jest niedostępne poza UWP — używamy XML + ToastNotificationManagerCompat.
internal static class FocusToast
{
    public static void ShowSwitchingTooOften()
    {
        var xml = new ToastContentBuilder()
            .AddText("Wellthentic")
            .AddText("Dużo przełączeń aktywnego okna w krótkim czasie. Wróć do jednego zadania.")
            .GetToastContent()
            .GetContent();

        var doc = new XmlDocument();
        doc.LoadXml(xml);

        var toast = new ToastNotification(doc);
        ToastNotificationManagerCompat.CreateToastNotifier().Show(toast);
    }
}
