#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## ToDoState Class

Stan reprezentujący nowo utworzone zadanie oczekujące na podjęcie \([ToDo](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.ToDo 'KolkoZadan\.Models\.TaskStatus\.ToDo')\)\.
Zezwala wyłącznie na rozpoczęcie realizacji przez przypisanego członka koła\.

```csharp
public class ToDoState : KolkoZadan.Domain.States.TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') → ToDoState
### Properties

<a name='KolkoZadan.Domain.States.ToDoState.Status'></a>

## ToDoState\.Status Property

Pobiera status [ToDo](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.ToDo 'KolkoZadan\.Models\.TaskStatus\.ToDo')\.

```csharp
public override KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')
### Methods

<a name='KolkoZadan.Domain.States.ToDoState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## ToDoState\.Start\(TaskItem, User\) Method

Rozpoczyna realizację zadania po weryfikacji uprawnień przypisanego wykonawcy i przełącza stan na [InProgressState](KolkoZadan.Domain.States.InProgressState.md 'KolkoZadan\.Domain\.States\.InProgressState')\.

```csharp
public override void Start(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.ToDoState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie przechodzące do realizacji\.

<a name='KolkoZadan.Domain.States.ToDoState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Przypisany członek koła podejmujący zadanie\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.ToDoState.md#KolkoZadan.Domain.States.ToDoState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.ToDoState\.Start\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.user') nie jest przypisanym członkiem koła\.