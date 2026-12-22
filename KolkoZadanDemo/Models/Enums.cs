namespace KolkoZadan.Models;

/// <summary>
/// Określa rolę użytkownika w systemie zarządzania zadaniami koła naukowego.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Lider projektu – może tworzyć zadania, odblokowywać je oraz weryfikować (zatwierdzać lub cofać do poprawy).
    /// </summary>
    ProjectLeader,

    /// <summary>
    /// Członek koła (wykonawca) – może podejmować przypisane zadania, zgłaszać blokady oraz przekazywać zadania do weryfikacji.
    /// </summary>
    ClubMember
}

/// <summary>
/// Określa aktualny status zadania w cyklu życia tablicy Kanban.
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Zadanie zostało utworzone i oczekuje na podjęcie przez przypisanego wykonawcę.
    /// </summary>
    ToDo,

    /// <summary>
    /// Zadanie jest aktualnie realizowane przez przypisanego wykonawcę.
    /// </summary>
    InProgress,

    /// <summary>
    /// Realizacja zadania została wstrzymana z powodu zgłoszonego problemu lub braku zasobów.
    /// </summary>
    Blocked,

    /// <summary>
    /// Zadanie zostało ukończone przez wykonawcę i oczekuje na weryfikację przez Lidera Projektu.
    /// </summary>
    Review,

    /// <summary>
    /// Zadanie zostało zatwierdzone przez Lidera Projektu; stan końcowy bez możliwości dalszych zmian.
    /// </summary>
    Done
}