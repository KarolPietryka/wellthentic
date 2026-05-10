# PRD — Wellthentic (focus companion, Windows)

Skrót decyzji z rozmowy (wymagania produktowe + MVP techniczne).

## 1. Problem i obietnica

Użytkownik traci fokus przez częste przełączanie kontekstu (okna / zadania). Produkt ma **przywracać uwagę na jedną rzecz naraz**, a nie ogólne „wellness”.

- **Przerwy:** w wizji produktu wspierają fokus (odświeżenie, granica bloków pracy) — **poza pierwszym zakresem kodu** ustalonym na MVP poniżej.
- **Detekcja skakania:** mierzy częste zmiany aktywnego okna i **daje krótkie, kontrolowane przypomnienie**, żeby wrócić do jednego zadania.

## 2. Persona i założenie pracy

- Pierwszy sensowny stack (wybór z rozmowy): **C# / WPF / .NET 8** pod Windows — najmniej tarć z API do monitorowania aktywnego okna.

## 3. MVP (must-have)


| Element          | Opis                                                                                                                                                |
| ---------------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| Platforma        | Windows, aplikacja desktopowa (`.exe`).                                                                                                             |
| Detekcja         | Zmiana **aktywnego okna** (foreground), bez keylogowania i bez czytania treści pól tekstowych.                                                      |
| Logika           | **Rolling window** czasu + licznik przełączeń; przy przekroczeniu progu → **toast** (powiadomienie systemowe).                                      |
| UI pomocnicze    | Proste okno (np. licznik / status) w celu weryfikacji, że hook działa — szczegół do implementacji.                                                  |
| Prywatność (MVP) | Tylko metadane potrzebne do heurystyki (czas, identyfikacja procesu / okna zgodnie z implementacją); brak wysyłki danych poza maszynę w tym etapie. |


### Domyślne parametry (ustalone w rozmowie)

- **Okno czasu:** 2 minuty — **bardzo czułe** (średnio jedno przełączenie co ~15 s przy progu 8); do łatwej zmiany w ustawieniach w kolejnych iteracjach.
- **Próg ostrzeżenia:** **8** przełączeń w obrębie okna czasu.
- **Cooldown:** **2 minuty** po pokazaniu toastu bez powtarzania tego samego typu alertu.

## 4. Poza MVP / fazy późniejsze

- **Overlay / „Clippy”** w prawym górnym rogu — osobowość, animacja; **ryzyko irytacji**; po walidacji MVP lub jako wyłączalny tryb.
- **Przerwy na timerze** — założone jako część wizji fokusu, **nie** w pierwszym commicie MVP ograniczonym do „przełączenia + toast”.
- **AI / analiza tonu wiadomości** (inspiracja Grammarly) — **osobny zakres**, kwestie zgody i prywatności; nie w pierwszym MVP.

## 5. Kierunek techniczny (wysoki poziom)

- Win32: `**SetWinEventHook`** + `EVENT_SYSTEM_FOREGROUND` (lub równoważna semantyka); unikać busy-pollingu `GetForegroundWindow` jako jedynego źródła.
- **Pułapka implementacyjna:** wątek instalujący hook musi **pompować komunikaty** Windows — typowo **wątek UI WPF**.
- Identyfikacja kontekstu: np. PID / nazwa procesu; opcjonalnie tytuł okna (wrażliwy — świadomie).
- Toast: mechanizm powiadomień **Windows 10/11** z poziomu .NET (konkretna biblioteka w implementacji).

## 6. Ryzyka i mitigacje


| Ryzyko                                             | Mitigacja                                                                                          |
| -------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| Fałszywe alarmy (IDE + przeglądarka + komunikator) | Progi, cooldown, debounce, listy wyjątków — do dopracowania po pierwszym buildzie.                 |
| Zaufanie użytkownika                               | Jasny opis „co jest zbierane”; lokalne przechowywanie; brak treści wpisywanych z klawiatury w MVP. |
| Nachalność jak stary Clippy                        | Domyślnie toast / minimalny UI; eskalacja wizualna tylko świadomie.                                |


## 7. Następny krok (poza tym dokumentem)

Implementacja w repozytorium: projekt **WPF .NET 8**, hook, rolling window, toast, wartości domyślne jak w sekcji 3 — po wyjściu z trybu planu / jednoznacznej zgodzie na commit kodu. Szczegółowa kolejność prac: [IMPLEMENTATION_STEPS.md](IMPLEMENTATION_STEPS.md).

---

*Dokument: skrót rozmowy; wersja robocza.*