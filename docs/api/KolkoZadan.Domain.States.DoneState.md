#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## DoneState Class

Stan końcowy reprezentujący zatwierdzone i zakończone zadanie \([Done](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Done 'KolkoZadan\.Models\.TaskStatus\.Done')\)\.
Nie nadpisuje żadnej operacji przejścia, dzięki czemu trwale blokuje dalsze zmiany statusu\.

```csharp
public class DoneState : KolkoZadan.Domain.States.TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') → DoneState
### Properties

<a name='KolkoZadan.Domain.States.DoneState.Status'></a>

## DoneState\.Status Property

Pobiera status [Done](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Done 'KolkoZadan\.Models\.TaskStatus\.Done')\.

```csharp
public override KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')