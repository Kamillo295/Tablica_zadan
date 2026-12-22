#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Models](KolkoZadan.Models.md 'KolkoZadan\.Models')

## UserRole Enum

Określa rolę użytkownika w systemie zarządzania zadaniami koła naukowego\.

```csharp
public enum UserRole
```
### Fields

<a name='KolkoZadan.Models.UserRole.ProjectLeader'></a>

`ProjectLeader` 0

Lider projektu – może tworzyć zadania, odblokowywać je oraz weryfikować \(zatwierdzać lub cofać do poprawy\)\.

<a name='KolkoZadan.Models.UserRole.ClubMember'></a>

`ClubMember` 1

Członek koła \(wykonawca\) – może podejmować przypisane zadania, zgłaszać blokady oraz przekazywać zadania do weryfikacji\.