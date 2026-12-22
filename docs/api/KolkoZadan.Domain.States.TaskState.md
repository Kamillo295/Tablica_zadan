#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain\.States](KolkoZadan.Domain.States.md 'KolkoZadan\.Domain\.States')

## TaskState Class

Abstrakcyjna klasa bazowa dla wszystkich stanów zadania we wzorcu projektowym Stan \(State\)\.
Domyślnie blokuje wszystkie przejścia między statusami; klasy pochodne nadpisują wyłącznie przejścia dozwolone w danym statusie\.

```csharp
public abstract class TaskState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TaskState

Derived  
↳ [BlockedState](KolkoZadan.Domain.States.BlockedState.md 'KolkoZadan\.Domain\.States\.BlockedState')  
↳ [DoneState](KolkoZadan.Domain.States.DoneState.md 'KolkoZadan\.Domain\.States\.DoneState')  
↳ [InProgressState](KolkoZadan.Domain.States.InProgressState.md 'KolkoZadan\.Domain\.States\.InProgressState')  
↳ [ReviewState](KolkoZadan.Domain.States.ReviewState.md 'KolkoZadan\.Domain\.States\.ReviewState')  
↳ [ToDoState](KolkoZadan.Domain.States.ToDoState.md 'KolkoZadan\.Domain\.States\.ToDoState')
### Properties

<a name='KolkoZadan.Domain.States.TaskState.Status'></a>

## TaskState\.Status Property

Pobiera wartość wyliczeniową [TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus') odpowiadającą temu stanowi\.

```csharp
public abstract KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')
### Methods

<a name='KolkoZadan.Domain.States.TaskState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## TaskState\.Approve\(TaskItem, User\) Method

Zatwierdza zadanie w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void Approve(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.Approve(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zatwierdzający zadanie\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy zatwierdzenie zadania jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.

<a name='KolkoZadan.Domain.States.TaskState.EnsureAssignedMember(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## TaskState\.EnsureAssignedMember\(TaskItem, User\) Method

Weryfikuje, czy przekazany użytkownik posiada rolę [ClubMember](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ClubMember 'KolkoZadan\.Models\.UserRole\.ClubMember') oraz jest przypisanym wykonawcą danego zadania \(bez rozróżniania wielkości liter\)\.

```csharp
protected static void EnsureAssignedMember(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.EnsureAssignedMember(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, względem którego sprawdzane jest przypisanie wykonawcy\.

<a name='KolkoZadan.Domain.States.TaskState.EnsureAssignedMember(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik podlegający weryfikacji uprawnień\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.TaskState.md#KolkoZadan.Domain.States.TaskState.EnsureAssignedMember(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.TaskState\.EnsureAssignedMember\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.user') nie posiada roli [ClubMember](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ClubMember 'KolkoZadan\.Models\.UserRole\.ClubMember') lub nie jest przypisany do [task](KolkoZadan.Domain.States.TaskState.md#KolkoZadan.Domain.States.TaskState.EnsureAssignedMember(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task 'KolkoZadan\.Domain\.States\.TaskState\.EnsureAssignedMember\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User\)\.task')\.

<a name='KolkoZadan.Domain.States.TaskState.EnsureLeader(KolkoZadan.Models.User)'></a>

## TaskState\.EnsureLeader\(User\) Method

Weryfikuje, czy przekazany użytkownik posiada rolę [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

```csharp
protected static void EnsureLeader(KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.EnsureLeader(KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik podlegający weryfikacji uprawnień\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.States.TaskState.md#KolkoZadan.Domain.States.TaskState.EnsureLeader(KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.States\.TaskState\.EnsureLeader\(KolkoZadan\.Models\.User\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

<a name='KolkoZadan.Domain.States.TaskState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string)'></a>

## TaskState\.Reject\(TaskItem, User, string\) Method

Cofa zadanie do poprawy w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void Reject(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user, string? comment);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik cofający zadanie do poprawy\.

<a name='KolkoZadan.Domain.States.TaskState.Reject(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).comment'></a>

`comment` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Opcjonalny komentarz z uwagami do poprawy\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy cofnięcie zadania do poprawy jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.

<a name='KolkoZadan.Domain.States.TaskState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string)'></a>

## TaskState\.ReportBlock\(TaskItem, User, string\) Method

Zgłasza blokadę dla zadania w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void ReportBlock(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user, string reason);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zgłaszający blokadę\.

<a name='KolkoZadan.Domain.States.TaskState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Opis przyczyny blokady\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy zgłoszenie blokady jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany w stanach pochodnych, gdy [reason](KolkoZadan.Domain.States.TaskState.md#KolkoZadan.Domain.States.TaskState.ReportBlock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User,string).reason 'KolkoZadan\.Domain\.States\.TaskState\.ReportBlock\(KolkoZadan\.Domain\.TaskItem, KolkoZadan\.Models\.User, string\)\.reason') jest pusty\.

<a name='KolkoZadan.Domain.States.TaskState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## TaskState\.Start\(TaskItem, User\) Method

Podejmuje zadanie do realizacji w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void Start(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.Start(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik wywołujący operację\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy podjęcie zadania jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.

<a name='KolkoZadan.Domain.States.TaskState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## TaskState\.SubmitForReview\(TaskItem, User\) Method

Zgłasza zadanie do weryfikacji w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void SubmitForReview(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.SubmitForReview(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zgłaszający zadanie do weryfikacji\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy zgłoszenie do weryfikacji jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.

<a name='KolkoZadan.Domain.States.TaskState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User)'></a>

## TaskState\.Unblock\(TaskItem, User\) Method

Odblokowuje zadanie w bieżącym stanie\.
Domyślna implementacja rzuca wyjątek [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')\.

```csharp
public virtual void Unblock(KolkoZadan.Domain.TaskItem task, KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.States.TaskState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).task'></a>

`task` [TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')

Zadanie, na którym wykonywana jest operacja\.

<a name='KolkoZadan.Domain.States.TaskState.Unblock(KolkoZadan.Domain.TaskItem,KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik odblokowujący zadanie\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy odblokowanie zadania jest niedozwolone w bieżącym stanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień\.