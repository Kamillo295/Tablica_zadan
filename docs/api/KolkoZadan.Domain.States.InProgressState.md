#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## InProgressState Class

Stan reprezentujący zadanie w trakcie realizacji \([InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress')\)\.
Zezwala przypisanemu członkowi koła na zgłoszenie blokady lub przekazanie zadania do weryfikacji\.

```csharp
public class InProgressState : KolkoZadan.Domain.States.TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState') → InProgressState
### Properties

<a name='KolkoZadan.Domain.States.InProgressState.Status'></a>

## InProgressState\.Status Property

Pobiera status [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress')\.

```csharp
public override KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')
### Methods

<a name='KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string)'></a>

## InProgressState\.ReportBlock\(TaskItem, User, string\) Method

Zapisuje opis blokady w [BlockReason](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.BlockReason 'KolkoZadan\.Domain\.TaskItem\.BlockReason') i przełącza stan zadania na [BlockedState](KolkoZadan.Domain.States.BlockedState.md 'KolkoZadan\.Domain\.States\.BlockedState')\.

```csharp
public override void ReportBlock(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user, string reason);
```
#### Parameters

<a name='KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, dla którego zgłaszana jest blokada\.

<a name='KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Przypisany członek koła zgłaszający blokadę\.

<a name='KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusty opis przyczyny blokady\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.InProgressState.md#KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user 'KolkoZadan\.Domain\.States\.InProgressState\.ReportBlock\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User, string\)\.user') nie jest przypisanym członkiem koła\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany, gdy [reason](KolkoZadan.Domain.States.InProgressState.md#KolkoZadan.Domain.States.InProgressState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).reason 'KolkoZadan\.Domain\.States\.InProgressState\.ReportBlock\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User, string\)\.reason') jest pusty lub zawiera wyłącznie białe znaki\.

<a name='KolkoZadan.Domain.States.InProgressState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## InProgressState\.SubmitForReview\(TaskItem, User\) Method

Przekazuje zrealizowane zadanie do weryfikacji przez Lidera Projektu, przełączając stan na [ReviewState](KolkoZadan.Domain.States.ReviewState.md 'KolkoZadan\.Domain\.States\.ReviewState')\.

```csharp
public override void SubmitForReview(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.InProgressState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie zgłaszane do weryfikacji\.

<a name='KolkoZadan.Domain.States.InProgressState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Przypisany członek koła zgłaszający zadanie\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.InProgressState.md#KolkoZadan.Domain.States.InProgressState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.InProgressState\.SubmitForReview\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.user') nie jest przypisanym członkiem koła\.