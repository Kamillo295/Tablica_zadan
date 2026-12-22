#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## BlockedState Class

Stan reprezentujący zablokowane zadanie oczekujące na decyzję Lidera Projektu \([Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked')\)\.
Zezwala wyłącznie Liderowi Projektu na odblokowanie zadania\.

```csharp
public class BlockedState : KolkoZadan.Domain.States.TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') → BlockedState
### Properties

<a name='KolkoZadan.Domain.States.BlockedState.Status'></a>

## BlockedState\.Status Property

Pobiera status [Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked')\.

```csharp
public override KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')
### Methods

<a name='KolkoZadan.Domain.States.BlockedState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## BlockedState\.Unblock\(TaskItem, User\) Method

Czyści [BlockReason](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.BlockReason 'KolkoZadan\.Domain\.TaskItem\.BlockReason') i przywraca zadanie do realizacji w stanie [InProgressState](KolkoZadan.Domain.States.InProgressState.md 'KolkoZadan\.Domain\.States\.InProgressState')\.

```csharp
public override void Unblock(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.BlockedState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zablokowane zadanie do wznowienia\.

<a name='KolkoZadan.Domain.States.BlockedState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Lider Projektu podejmujący decyzję o odblokowaniu\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.BlockedState.md#KolkoZadan.Domain.States.BlockedState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.BlockedState\.Unblock\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.