#### [KolkoZadan](README.md 'README')

## KolkoZadan\.Domain\.States Namespace

| Classes | |
| :--- | :--- |
| [BlockedState](KolkoZadan.Domain.States.BlockedState.md 'KolkoZadan\.Domain\.States\.BlockedState') | Stan reprezentujący zablokowane zadanie oczekujące na decyzję Lidera Projektu \([Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked')\)\. Zezwala wyłącznie Liderowi Projektu na odblokowanie zadania\. |
| [DoneState](KolkoZadan.Domain.States.DoneState.md 'KolkoZadan\.Domain\.States\.DoneState') | Stan końcowy reprezentujący zatwierdzone i zakończone zadanie \([Done](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Done 'KolkoZadan\.Models\.TaskStatus\.Done')\)\. Nie nadpisuje żadnej operacji przejścia, dzięki czemu trwale blokuje dalsze zmiany statusu\. |
| [InProgressState](KolkoZadan.Domain.States.InProgressState.md 'KolkoZadan\.Domain\.States\.InProgressState') | Stan reprezentujący zadanie w trakcie realizacji \([InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress')\)\. Zezwala przypisanemu członkowi koła na zgłoszenie blokady lub przekazanie zadania do weryfikacji\. |
| [ReviewState](KolkoZadan.Domain.States.ReviewState.md 'KolkoZadan\.Domain\.States\.ReviewState') | Stan reprezentujący zadanie zgłoszone do weryfikacji \([Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review')\)\. Zezwala wyłącznie Liderowi Projektu na zatwierdzenie zadania lub cofnięcie go do poprawy\. |
| [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') | Abstrakcyjna klasa bazowa dla wszystkich stanów zadania we wzorcu projektowym Stan \(State\)\. Domyślnie blokuje wszystkie przejścia między statusami; klasy pochodne nadpisują wyłącznie przejścia dozwolone w danym statusie\. |
| [ToDoState](KolkoZadan.Domain.States.ToDoState.md 'KolkoZadan\.Domain\.States\.ToDoState') | Stan reprezentujący nowo utworzone zadanie oczekujące na podjęcie \([ToDo](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.ToDo 'KolkoZadan\.Models\.TaskStatus\.ToDo')\)\. Zezwala wyłącznie na rozpoczęcie realizacji przez przypisanego członka koła\. |
