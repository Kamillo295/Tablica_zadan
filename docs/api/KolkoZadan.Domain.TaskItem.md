#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain](KolkoZadan.Domain.md 'KolkoZadan\.Domain')

## TaskItem Class

Reprezentuje pojedyncze zadanie na tablicy koła naukowego\.
Pełni rolę kontekstu we wzorcu projektowym Stan \(State\), delegując operacje zmiany statusu do bieżącego obiektu [TaskState](KolkoZadan.Domain.States.TaskState.md 'KolkoZadan\.Domain\.States\.TaskState')\.

```csharp
public class TaskItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TaskItem
### Constructors

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User)'></a>

## TaskItem\(int, string, string, string, User\) Constructor

Tworzy nowe zadanie w statusie początkowym [ToDo](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.ToDo 'KolkoZadan\.Models\.TaskStatus\.ToDo')\.

```csharp
public TaskItem(int id, string title, string description, string assignee, KolkoZadan.Models.User createdBy);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).id'></a>

`id` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Identyfikator zadania\.

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).title'></a>

`title` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusty tytuł zadania\.

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).description'></a>

`description` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Opis zadania\.

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).assignee'></a>

`assignee` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusta nazwa przypisanego wykonawcy\.

<a name='KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).createdBy'></a>

`createdBy` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik tworzący zadanie \(wymagana rola [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\)\.

#### Exceptions

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [createdBy](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).createdBy 'KolkoZadan\.Domain\.TaskItem\.TaskItem\(int, string, string, string, KolkoZadan\.Models\.User\)\.createdBy') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany, gdy [title](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).title 'KolkoZadan\.Domain\.TaskItem\.TaskItem\(int, string, string, string, KolkoZadan\.Models\.User\)\.title') lub [assignee](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.TaskItem(int,string,string,string,KolkoZadan.Models.User).assignee 'KolkoZadan\.Domain\.TaskItem\.TaskItem\(int, string, string, string, KolkoZadan\.Models\.User\)\.assignee') są puste lub zawierają wyłącznie białe znaki\.
### Properties

<a name='KolkoZadan.Domain.TaskItem.Assignee'></a>

## TaskItem\.Assignee Property

Pobiera nazwę członka koła przypisanego do realizacji zadania\.

```csharp
public string Assignee { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='KolkoZadan.Domain.TaskItem.BlockReason'></a>

## TaskItem\.BlockReason Property

Pobiera opis przyczyny blokady zadania, gdy znajduje się ono w statusie [Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked'), lub [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), jeśli zadanie nie jest zablokowane\.

```csharp
public string? BlockReason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='KolkoZadan.Domain.TaskItem.Description'></a>

## TaskItem\.Description Property

Pobiera szczegółowy opis zadania\.

```csharp
public string Description { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='KolkoZadan.Domain.TaskItem.Id'></a>

## TaskItem\.Id Property

Pobiera unikalny identyfikator zadania\.

```csharp
public int Id { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='KolkoZadan.Domain.TaskItem.ReviewComment'></a>

## TaskItem\.ReviewComment Property

Pobiera opcjonalny komentarz z weryfikacji dodany przez Lidera Projektu przy cofnięciu zadania do poprawy\.

```csharp
public string? ReviewComment { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='KolkoZadan.Domain.TaskItem.Status'></a>

## TaskItem\.Status Property

Pobiera aktualny status zadania wynikający z jego bieżącego stanu\.

```csharp
public KolkoZadan.Models.TaskStatus Status { get; }
```

#### Property Value
[TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')

<a name='KolkoZadan.Domain.TaskItem.Title'></a>

## TaskItem\.Title Property

Pobiera tytuł zadania\.

```csharp
public string Title { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='KolkoZadan.Domain.TaskItem.Approve(KolkoZadan.Models.User)'></a>

## TaskItem\.Approve\(User\) Method

Zatwierdza zweryfikowane zadanie, zmieniając jego status z [Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review') na końcowy [Done](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Done 'KolkoZadan\.Models\.TaskStatus\.Done')\.

```csharp
public void Approve(KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.Approve(KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zatwierdzający zadanie \(wymagana rola [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\)\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na zatwierdzenie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.Approve(KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.TaskItem\.Approve\(KolkoZadan\.Models\.User\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

<a name='KolkoZadan.Domain.TaskItem.Reject(KolkoZadan.Models.User,string)'></a>

## TaskItem\.Reject\(User, string\) Method

Cofa zadanie z weryfikacji do poprawy, zmieniając jego status z [Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review') na [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress') i zapisując opcjonalny komentarz w [ReviewComment](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.ReviewComment 'KolkoZadan\.Domain\.TaskItem\.ReviewComment')\.

```csharp
public void Reject(KolkoZadan.Models.User user, string? comment=null);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.Reject(KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik cofający zadanie do poprawy \(wymagana rola [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\)\.

<a name='KolkoZadan.Domain.TaskItem.Reject(KolkoZadan.Models.User,string).comment'></a>

`comment` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Opcjonalny komentarz opisujący wymagane poprawki\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na cofnięcie do poprawy\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.Reject(KolkoZadan.Models.User,string).user 'KolkoZadan\.Domain\.TaskItem\.Reject\(KolkoZadan\.Models\.User, string\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.

<a name='KolkoZadan.Domain.TaskItem.ReportBlock(KolkoZadan.Models.User,string)'></a>

## TaskItem\.ReportBlock\(User, string\) Method

Zgłasza blokadę w trakcie realizacji zadania, zmieniając jego status z [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress') na [Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked')\.

```csharp
public void ReportBlock(KolkoZadan.Models.User user, string reason);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.ReportBlock(KolkoZadan.Models.User,string).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zgłaszający blokadę \(wymagany przypisany [ClubMember](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ClubMember 'KolkoZadan\.Models\.UserRole\.ClubMember')\)\.

<a name='KolkoZadan.Domain.TaskItem.ReportBlock(KolkoZadan.Models.User,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusty opis przyczyny blokady lub brakujących zasobów\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na zgłoszenie blokady\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.ReportBlock(KolkoZadan.Models.User,string).user 'KolkoZadan\.Domain\.TaskItem\.ReportBlock\(KolkoZadan\.Models\.User, string\)\.user') nie jest przypisanym członkiem koła\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany, gdy [reason](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.ReportBlock(KolkoZadan.Models.User,string).reason 'KolkoZadan\.Domain\.TaskItem\.ReportBlock\(KolkoZadan\.Models\.User, string\)\.reason') jest pusty lub zawiera wyłącznie białe znaki\.

<a name='KolkoZadan.Domain.TaskItem.Start(KolkoZadan.Models.User)'></a>

## TaskItem\.Start\(User\) Method

Podejmuje zadanie do realizacji, zmieniając jego status z [ToDo](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.ToDo 'KolkoZadan\.Models\.TaskStatus\.ToDo') na [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress')\.

```csharp
public void Start(KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.Start(KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik podejmujący zadanie \(wymagany przypisany [ClubMember](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ClubMember 'KolkoZadan\.Models\.UserRole\.ClubMember')\)\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na jego podjęcie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.Start(KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.TaskItem\.Start\(KolkoZadan\.Models\.User\)\.user') nie jest przypisanym członkiem koła\.

<a name='KolkoZadan.Domain.TaskItem.SubmitForReview(KolkoZadan.Models.User)'></a>

## TaskItem\.SubmitForReview\(User\) Method

Zgłasza realizowane zadanie do weryfikacji, zmieniając jego status z [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress') na [Review](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Review 'KolkoZadan\.Models\.TaskStatus\.Review')\.

```csharp
public void SubmitForReview(KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.SubmitForReview(KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik zgłaszający zadanie do weryfikacji \(wymagany przypisany [ClubMember](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ClubMember 'KolkoZadan\.Models\.UserRole\.ClubMember')\)\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na zgłoszenie do weryfikacji\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.SubmitForReview(KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.TaskItem\.SubmitForReview\(KolkoZadan\.Models\.User\)\.user') nie jest przypisanym członkiem koła\.

<a name='KolkoZadan.Domain.TaskItem.Unblock(KolkoZadan.Models.User)'></a>

## TaskItem\.Unblock\(User\) Method

Odblokowuje zadanie po analizie problemu, przywracając jego status z [Blocked](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.Blocked 'KolkoZadan\.Models\.TaskStatus\.Blocked') na [InProgress](KolkoZadan.Models.TaskStatus.md#KolkoZadan.Models.TaskStatus.InProgress 'KolkoZadan\.Models\.TaskStatus\.InProgress') i czyszcząc [BlockReason](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.BlockReason 'KolkoZadan\.Domain\.TaskItem\.BlockReason')\.

```csharp
public void Unblock(KolkoZadan.Models.User user);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskItem.Unblock(KolkoZadan.Models.User).user'></a>

`user` [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')

Użytkownik odblokowujący zadanie \(wymagana rola [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\)\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Rzucany, gdy bieżący status zadania nie pozwala na odblokowanie\.

[System\.UnauthorizedAccessException](https://learn.microsoft.com/en-us/dotnet/api/system.unauthorizedaccessexception 'System\.UnauthorizedAccessException')  
Rzucany, gdy [user](KolkoZadan.Domain.TaskItem.md#KolkoZadan.Domain.TaskItem.Unblock(KolkoZadan.Models.User).user 'KolkoZadan\.Domain\.TaskItem\.Unblock\(KolkoZadan\.Models\.User\)\.user') nie posiada roli [ProjectLeader](KolkoZadan.Models.UserRole.md#KolkoZadan.Models.UserRole.ProjectLeader 'KolkoZadan\.Models\.UserRole\.ProjectLeader')\.