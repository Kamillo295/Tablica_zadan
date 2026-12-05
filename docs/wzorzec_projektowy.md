# Wybór wzorca projektowego – Stan (State)

* **Projekt:** Aplikacja konsolowa „Kółko Zadań” (C# / .NET)
* **Wybrany wzorzec:** Stan (*State*) – wzorzec czynnościowy
* **Źródło:** [Refactoring.Guru – Stan (State)](https://refactoring.guru/pl/design-patterns/state)

---

## 1. Jaki problem rozwiązuje wzorzec?

Głównym zadaniem aplikacji **„Kółko Zadań”** jest pilnowanie cyklu życia zadania w 5 statusach (`To Do`, `In Progress`, `Blocked`, `Review`, `Done`) zgodnie z macierzą przejść oraz uprawnieniami ról (`Lider Projektu` i `Członek Koła`):

* `Członek Koła` podejmuje zadanie (`To Do` → `In Progress`), zgłasza blokadę (`Blocked`) lub oddaje je do weryfikacji (`Review`).
* `Lider Projektu` odblokowuje zablokowane zadanie (`Blocked` → `In Progress`), zatwierdza je (`Done`) lub cofa do poprawy (`In Progress`).
* Zadanie ze statusem `Done` nie może już zmieniać swojego statusu.

Bez wzorca projektowego obsługa tych zasad wymagałaby rozbudowanych instrukcji `if/else` lub `switch` sprawdzających w każdej metodzie jednocześnie aktualny status i rolę użytkownika. Taki kod szybko staje się nieczytelny, łatwo w nim pominąć niedozwolone przejście, a dodanie kolejnego statusu wymusza przerabianie całej klasy.

Wzorzec **Stan** przenosi reguły każdego statusu do osobnej, małej klasy. Obiekt zadania przekazuje operacje do swojego bieżącego stanu, który sam sprawdza, czy dane przejście jest legalne, i przełącza zadanie w kolejny stan albo blokuje operację.

---

## 2. W którym miejscu systemu zostanie zastosowany?

Wzorzec zostanie użyty w środkowej warstwie architektury – **Logika Aplikacji**, z pełnym oddzieleniem od konsoli (UI) oraz zapisu do pliku JSON.

Struktura rozwiązania obejmuje wyłącznie niezbędne klasy:
* **`TaskItem` (Kontekst)** – klasa zadania przechowująca jego dane oraz aktualny obiekt stanu i delegująca do niego operacje zmiany statusu.
* **`TaskState` (Abstrakcyjna klasa bazowa stanu)** – definiuje wspólny zestaw metod zmiany statusu, które domyślnie blokują niedozwolone przejścia.
* **5 klas konkretnych stanów** (`ToDoState`, `InProgressState`, `BlockedState`, `ReviewState`, `DoneState`) – każda nadpisuje wyłącznie przejścia dozwolone w danym statusie oraz sprawdza wymaganą rolę (np. `DoneState` nie nadpisuje żadnego przejścia, dzięki czemu trwale blokuje zadanie).

Dzięki oddzieleniu tej warstwy od konsoli i plików logikę przejść można uruchomić w prostym demo bez UI, a następnie łatwo pokryć testami jednostkowymi (TDD).

---

## 3. Dlaczego został wybrany właśnie ten wzorzec?

* **Naturalne odwzorowanie procesu:** Diagram BPMN oraz macierz statusów w wymaganiach wprost opisują maszynę stanów – wzorzec *Stan* realizuje ją bez sztucznego komplikowania projektu.
* **Obsługa kluczowych wymagań (*Must Have*):** Wzorzec rozwiązuje główny problem aplikacji (poprawność przejść i kontrolę ról), a nie funkcję poboczną.
* **Prosta implementacja i czytelny kod:** Zamiast dużego `switch`, każda klasa stanu ma kilkanaście linijek kodu i jedną odpowiedzialność (SRP), a dodanie nowego statusu nie wymaga zmian w istniejących stanach (OCP).
* **Lepsze dopasowanie niż inne wzorce:** Wzorce takie jak *Strategia* (np. pod filtrowanie) czy *Obserwator* (np. pod historię zmian) dotyczyłyby wymagań o niższym priorytecie (*Should/Could Have*), które w C# prościej napisać bez dodatkowych warstw abstrakcji.
