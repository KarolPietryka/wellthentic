# Kroki implementacyjne (MVP)

Parametry i zakres: [PRD.md](PRD.md).

1. **Środowisko**
   - Visual Studio 2022 + workload .NET desktop (albo SDK .NET 8 + edytor)
   - Windows 10/11

2. **Projekt WPF**
   - Nowa aplikacja WPF, .NET 8
   - Build i uruchomienie działają

3. **Hook na aktywne okno**
   - P/Invoke: `SetWinEventHook` / `UnhookWinEventHook`, zdarzenie `EVENT_SYSTEM_FOREGROUND`, `WINEVENT_OUTOFCONTEXT`
   - Instalacja hooka na wątku UI (np. po `Loaded`)
   - Log każdego przełączenia; `Unhook` przy zamknięciu aplikacji

4. **Metadane**
   - Z okna: PID, nazwa pliku `.exe` (bez treści pól / keylogu)
   - Opcjonalnie tytuł okna — tylko lokalnie

5. **Licznik**
   - Rolling window 2 min, próg 8 przełączeń, cooldown 2 min po alercie
   - Opcjonalnie: ignoruj to samo `exe` w ciągu ~300–500 ms
   - Sygnał do UI po przekroczeniu progu (najpierw może być tylko log)

6. **Toast**
   - Powiadomienie Windows 10/11 (AUMID / skrót jeśli trzeba)
   - Jeden toast, respektuj cooldown

7. **Okno**
   - Licznik w oknie, ostatni `exe`, status hooka

8. **Koniec MVP**
   - Test na IDE + przeglądarka + komunikator
   - README: build, run, co jest zbierane lokalnie

**Później:** tray, ustawienia w pliku, przerwy, overlay Clippy, AI.
