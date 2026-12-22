#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Models](KolkoZadan.Models.md 'KolkoZadan\.Models')

## TaskStatus Enum

Określa aktualny status zadania w cyklu życia tablicy Kanban\.

```csharp
public enum TaskStatus
```
### Fields

<a name='KolkoZadan.Models.TaskStatus.ToDo'></a>

`ToDo` 0

Zadanie zostało utworzone i oczekuje na podjęcie przez przypisanego wykonawcę\.

<a name='KolkoZadan.Models.TaskStatus.InProgress'></a>

`InProgress` 1

Zadanie jest aktualnie realizowane przez przypisanego wykonawcę\.

<a name='KolkoZadan.Models.TaskStatus.Blocked'></a>

`Blocked` 2

Realizacja zadania została wstrzymana z powodu zgłoszonego problemu lub braku zasobów\.

<a name='KolkoZadan.Models.TaskStatus.Review'></a>

`Review` 3

Zadanie zostało ukończone przez wykonawcę i oczekuje na weryfikację przez Lidera Projektu\.

<a name='KolkoZadan.Models.TaskStatus.Done'></a>

`Done` 4

Zadanie zostało zatwierdzone przez Lidera Projektu; stan końcowy bez możliwości dalszych zmian\.