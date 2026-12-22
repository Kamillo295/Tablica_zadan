#### [KolkoZadan](README.md 'README')
### [KolkoZadan\.Domain](KolkoZadan.Domain.md 'KolkoZadan\.Domain')

## TaskFilter Class

Udostępnia statyczne metody filtrowania kolekcji zadań według statusu oraz przypisanego wykonawcy\.

```csharp
public static class TaskFilter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TaskFilter
### Methods

<a name='KolkoZadan.Domain.TaskFilter.ByAssignee(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,string)'></a>

## TaskFilter\.ByAssignee\(IEnumerable\<TaskItem\>, string\) Method

Filtruje przekazaną kolekcję zadań, zwracając wyłącznie zadania przypisane do wskazanego wykonawcy \(bez rozróżniania wielkości liter\)\.

```csharp
public static System.Collections.Generic.List<KolkoZadan.Domain.TaskItem> ByAssignee(System.Collections.Generic.IEnumerable<KolkoZadan.Domain.TaskItem> tasks, string assignee);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskFilter.ByAssignee(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,string).tasks'></a>

`tasks` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Kolekcja zadań do przefiltrowania\.

<a name='KolkoZadan.Domain.TaskFilter.ByAssignee(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,string).assignee'></a>

`assignee` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Niepusta nazwa przypisanego wykonawcy\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
Lista zadań przypisanych do [assignee](KolkoZadan.Domain.TaskFilter.md#KolkoZadan.Domain.TaskFilter.ByAssignee(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,string).assignee 'KolkoZadan\.Domain\.TaskFilter\.ByAssignee\(System\.Collections\.Generic\.IEnumerable\<KolkoZadan\.Domain\.TaskItem\>, string\)\.assignee') \(pusta lista w przypadku braku dopasowań\)\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Rzucany, gdy [assignee](KolkoZadan.Domain.TaskFilter.md#KolkoZadan.Domain.TaskFilter.ByAssignee(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,string).assignee 'KolkoZadan\.Domain\.TaskFilter\.ByAssignee\(System\.Collections\.Generic\.IEnumerable\<KolkoZadan\.Domain\.TaskItem\>, string\)\.assignee') jest pusty lub zawiera wyłącznie białe znaki\.

<a name='KolkoZadan.Domain.TaskFilter.ByStatus(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,KolkoZadan.Models.TaskStatus)'></a>

## TaskFilter\.ByStatus\(IEnumerable\<TaskItem\>, TaskStatus\) Method

Filtruje przekazaną kolekcję zadań, zwracając wyłącznie zadania o wskazanym statusie z zachowaniem pierwotnej kolejności\.

```csharp
public static System.Collections.Generic.List<KolkoZadan.Domain.TaskItem> ByStatus(System.Collections.Generic.IEnumerable<KolkoZadan.Domain.TaskItem> tasks, KolkoZadan.Models.TaskStatus status);
```
#### Parameters

<a name='KolkoZadan.Domain.TaskFilter.ByStatus(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,KolkoZadan.Models.TaskStatus).tasks'></a>

`tasks` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Kolekcja zadań do przefiltrowania\.

<a name='KolkoZadan.Domain.TaskFilter.ByStatus(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,KolkoZadan.Models.TaskStatus).status'></a>

`status` [TaskStatus](KolkoZadan.Models.TaskStatus.md 'KolkoZadan\.Models\.TaskStatus')

Docelowy status, według którego filtrowane są zadania\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[TaskItem](KolkoZadan.Domain.TaskItem.md 'KolkoZadan\.Domain\.TaskItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
Lista zadań posiadających status równy [status](KolkoZadan.Domain.TaskFilter.md#KolkoZadan.Domain.TaskFilter.ByStatus(System.Collections.Generic.IEnumerable_KolkoZadan.Domain.TaskItem_,KolkoZadan.Models.TaskStatus).status 'KolkoZadan\.Domain\.TaskFilter\.ByStatus\(System\.Collections\.Generic\.IEnumerable\<KolkoZadan\.Domain\.TaskItem\>, KolkoZadan\.Models\.TaskStatus\)\.status') \(pusta lista w przypadku braku dopasowań\)\.