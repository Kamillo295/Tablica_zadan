using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Models;

namespace KolkoZadan.Domain.States;

/// <summary>
/// Abstrakcyjna klasa bazowa dla wszystkich stanów zadania we wzorcu projektowym Stan (State).
/// Domyślnie blokuje wszystkie przejścia między statusami; klasy pochodne nadpisują wyłącznie przejścia dozwolone w danym statusie.
/// </summary>
public abstract class TaskState
{
    /// <summary>
    /// Pobiera wartość wyliczeniową <see cref="TaskStatus"/> odpowiadającą temu stanowi.
    /// </summary>
    public abstract TaskStatus Status { get; }

    /// <summary>
    /// Podejmuje zadanie do realizacji w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik wywołujący operację.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy podjęcie zadania jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    public virtual void Start(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można podjąć zadania w statusie {Status}.");

    /// <summary>
    /// Zgłasza blokadę dla zadania w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik zgłaszający blokadę.</param>
    /// <param name="reason">Opis przyczyny blokady.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy zgłoszenie blokady jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    /// <exception cref="ArgumentException">Rzucany w stanach pochodnych, gdy <paramref name="reason"/> jest pusty.</exception>
    public virtual void ReportBlock(TaskItem task, User user, string reason) =>
        throw new InvalidOperationException($"Nie można zgłosić blokady w statusie {Status}.");

    /// <summary>
    /// Odblokowuje zadanie w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik odblokowujący zadanie.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy odblokowanie zadania jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    public virtual void Unblock(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można odblokować zadania w statusie {Status}.");

    /// <summary>
    /// Zgłasza zadanie do weryfikacji w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik zgłaszający zadanie do weryfikacji.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy zgłoszenie do weryfikacji jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    public virtual void SubmitForReview(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można zgłosić do weryfikacji w statusie {Status}.");

    /// <summary>
    /// Zatwierdza zadanie w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik zatwierdzający zadanie.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy zatwierdzenie zadania jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    public virtual void Approve(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można zatwierdzić zadania w statusie {Status}.");

    /// <summary>
    /// Cofa zadanie do poprawy w bieżącym stanie.
    /// Domyślna implementacja rzuca wyjątek <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <param name="task">Zadanie, na którym wykonywana jest operacja.</param>
    /// <param name="user">Użytkownik cofający zadanie do poprawy.</param>
    /// <param name="comment">Opcjonalny komentarz z uwagami do poprawy.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy cofnięcie zadania do poprawy jest niedozwolone w bieżącym stanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany w stanach pochodnych, gdy użytkownik nie posiada wymaganych uprawnień.</exception>
    public virtual void Reject(TaskItem task, User user, string? comment) =>
        throw new InvalidOperationException($"Nie można cofnąć do poprawy w statusie {Status}.");

    /// <summary>
    /// Weryfikuje, czy przekazany użytkownik posiada rolę <see cref="UserRole.ProjectLeader"/>.
    /// </summary>
    /// <param name="user">Użytkownik podlegający weryfikacji uprawnień.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    protected static void EnsureLeader(User user)
    {
        if (user.Role != UserRole.ProjectLeader)
            throw new UnauthorizedAccessException("Ta operacja wymaga roli Lidera Projektu.");
    }

    /// <summary>
    /// Weryfikuje, czy przekazany użytkownik posiada rolę <see cref="UserRole.ClubMember"/> oraz jest przypisanym wykonawcą danego zadania (bez rozróżniania wielkości liter).
    /// </summary>
    /// <param name="task">Zadanie, względem którego sprawdzane jest przypisanie wykonawcy.</param>
    /// <param name="user">Użytkownik podlegający weryfikacji uprawnień.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ClubMember"/> lub nie jest przypisany do <paramref name="task"/>.</exception>
    protected static void EnsureAssignedMember(TaskItem task, User user)
    {
        if (user.Role != UserRole.ClubMember)
            throw new UnauthorizedAccessException("Ta operacja wymaga roli Członka Koła.");

        if (!string.Equals(task.Assignee, user.Name, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Możesz modyfikować tylko zadania przypisane do siebie.");
    }
}