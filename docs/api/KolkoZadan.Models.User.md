#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Models](KolkoZadan.Models.md 'KolkoZadan\.Models')

## User Class

Reprezentuje użytkownika systemu wraz z przypisaną mu rolą\.

```csharp
public class User
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → User
### Constructors

<a name='KolkoZadan.Models.User.User(string,KolkoZadan.Models.UserRole)'></a>

## User\(string, UserRole\) Constructor

Inicjalizuje nową instancję klasy [User](KolkoZadan.Models.User.md 'KolkoZadan\.Models\.User')\.

```csharp
public User(string name, KolkoZadan.Models.UserRole role);
```
#### Parameters

<a name='KolkoZadan.Models.User.User(string,KolkoZadan.Models.UserRole).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusta nazwa użytkownika\.

<a name='KolkoZadan.Models.User.User(string,KolkoZadan.Models.UserRole).role'></a>

`role` [UserRole](KolkoZadan.Models.UserRole.md 'KolkoZadan\.Models\.UserRole')

Rola użytkownika w projekcie\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany, gdy [name](KolkoZadan.Models.User.md#KolkoZadan.Models.User.User(string,KolkoZadan.Models.UserRole).name 'KolkoZadan\.Models\.User\.User\(string, KolkoZadan\.Models\.UserRole\)\.name') jest pusty lub zawiera wyłącznie białe znaki\.
### Properties

<a name='KolkoZadan.Models.User.Name'></a>

## User\.Name Property

Pobiera nazwę \(identyfikator\) użytkownika\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='KolkoZadan.Models.User.Role'></a>

## User\.Role Property

Pobiera rolę użytkownika określającą jego uprawnienia w systemie\.

```csharp
public KolkoZadan.Models.UserRole Role { get; }
```

#### Property Value
[UserRole](KolkoZadan.Models.UserRole.md 'KolkoZadan\.Models\.UserRole')