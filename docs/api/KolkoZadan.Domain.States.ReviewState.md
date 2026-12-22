#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## ReviewState Class

Stan reprezentujący zadanie zgłoszone do weryfikacji \([Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review')\)\.
Zezwala wyłącznie Liderowi Projektu na zatwierdzenie zadania lub cofnięcie go do poprawy\.

```csharp
public class ReviewState : KolkoZadan.Domain.States.TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') → ReviewState
### Properties

<a name='KolkoZadan.Domain.States.ReviewState.Status'></a>

## ReviewState\.Status Property

Pobiera status [Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review')\.

```csharp
public override KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')
### Methods

<a name='KolkoZadan.Domain.States.ReviewState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## ReviewState\.Approve\(TaskItem, User\) Method

Zatwierdza wykonanie zadania i przełącza je w końcowy stan [DoneState](KolkoZadan.Domain.States.DoneState.md 'KolkoZadan\.Domain\.States\.DoneState')\.

```csharp
public override void Approve(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.ReviewState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie podlegające zatwierdzeniu\.

<a name='KolkoZadan.Domain.States.ReviewState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Lider Projektu zatwierdzający zadanie\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.ReviewState.md#KolkoZadan.Domain.States.ReviewState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.ReviewState\.Approve\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

<a name='KolkoZadan.Domain.States.ReviewState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string)'></a>

## ReviewState\.Reject\(TaskItem, User, string\) Method

Zapisuje opcjonalny komentarz w [ReviewComment](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.ReviewComment 'KolkoZadan\.Domain\.TaskItem\.ReviewComment') i cofa zadanie do stanu [InProgressState](KolkoZadan.Domain.States.InProgressState.md 'KolkoZadan\.Domain\.States\.InProgressState')\.

```csharp
public override void Reject(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user, string? comment);
```
#### Parameters

<a name='KolkoZadan.Domain.States.ReviewState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie cofane do poprawy\.

<a name='KolkoZadan.Domain.States.ReviewState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Lider Projektu cofający zadanie\.

<a name='KolkoZadan.Domain.States.ReviewState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).comment'></a>

`comment` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Opcjonalny komentarz z uwagami do poprawy\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.ReviewState.md#KolkoZadan.Domain.States.ReviewState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user 'KolkoZadan\.Domain\.States\.ReviewState\.Reject\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User, string\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.