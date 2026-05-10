# Wellthentic (MVP)

Aplikacja desktopowa **WPF / .NET 8** dla Windows 10/11: wykrywa częste przełączanie aktywnego okna i pokazuje **toast** po przekroczeniu progu. Szczegóły produktu: [PRD.md](PRD.md), kolejność prac: [IMPLEMENTATION_STEPS.md](IMPLEMENTATION_STEPS.md).

## Wymagania

- Windows 10 lub 11  
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (lub nowszy SDK z targetem `net8.0-windows`)

## Build i uruchomienie

Z katalogu repozytorium:

```powershell
dotnet build .\Wellthentic.sln -c Release
dotnet run --project .\Wellthentic\Wellthentic.csproj -c Release
```

Alternatywnie: otwórz `Wellthentic.sln` w Visual Studio 2022 (workload **.NET desktop development**) i uruchom (F5).

## Zachowanie (MVP)

| Parametr | Wartość |
|----------|---------|
| Okno czasu | 2 minuty (rolling) |
| Próg | 8 przełączeń |
| Cooldown po alercie | 2 minuty |
| Debounce | to samo `exe` w ciągu **400 ms** — nie liczy podwójnie szybkich powtórzeń tego samego procesu |

- Hook: `SetWinEventHook` + `EVENT_SYSTEM_FOREGROUND`, `WINEVENT_OUTOFCONTEXT`; instalacja przy starcie okna (wątek UI z pętlą komunikatów). Przy zamknięciu aplikacji: `UnhookWinEventHook`.
- Zbierane metadane (lokalnie, bez wysyłki): **PID**, **nazwa pliku `.exe`** aktywnego okna. **Tytuł okna nie jest odczytywany** (mniej danych wrażliwych).
- UI: licznik w oknie 2 min, ostatni PID/proces, status hooka.

## Powiadomienia (toast)

Używana jest biblioteka **Microsoft.Toolkit.Uwp.Notifications**: treść z `ToastContentBuilder`, wysłanie przez `ToastNotificationManagerCompat` (toast „jak najprostszy”, bez własnej ikony / AUMID).

**Ograniczenie MVP:** w pełni spersonalizowane powiadomienia (stała ikona, własny **AUMID**, skrót w Menu Start) wymagają dodatkowej konfiguracji instalatora / skrótu. W tej wersji toast może wyświetlać się z domyślną ikoną / etykietą aplikacji systemu; jeśli powiadomienia są wyłączone w ustawieniach Windows, toast może się nie pojawić — licznik w oknie nadal działa.

## Prywatność

Dane są przetwarzane **tylko na Twoim komputerze**. Nie ma w MVP telemetrii ani wysyłki na serwer. Nie ma keylogu ani odczytu treści pól tekstowych — tylko zdarzenie pierwszoplanowego okna i identyfikacja procesu jak wyżej.

## Test ręczny (sugestia)

Szybko przełączaj się między np. IDE, przeglądarką i komunikatorem aż licznik w oknie przekroczy 8 w ciągu 2 minut — powinien pojawić się toast, a następnie **2 min** przerwy przed kolejnym alertem tego typu (cooldown).
