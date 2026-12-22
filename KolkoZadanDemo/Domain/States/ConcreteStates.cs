using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Models;

namespace KolkoZadan.Domain.States;

/// <summary>
/// Stan reprezentujący nowo utworzone zadanie oczekujące na podjęcie (<see cref="TaskStatus.ToDo"/>).
/// Zezwala wyłącznie na rozpoczęcie realizacji przez przypisanego członka koła.
/// </summary>
public class ToDoState : TaskState
{
    /// <summary>
    /// Pobiera status <see cref="TaskStatus.ToDo"/>.
    /// </summary>
    public override TaskStatus Status => TaskStatus.ToDo;

    /// <summary>
    /// Rozpoczyna realizację zadania po weryfikacji uprawnień przypisanego wykonawcy i przełącza stan na <see cref="InProgressState"/>.
    /// </summary>
    /// <param name="task">Zadanie przechodzące do realizacji.</param>
    /// <param name="user">Przypisany członek koła podejmujący zadanie.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    public override void Start(TaskItem task, User user)
    {
        EnsureAssignedMember(task, user);
        task.SetState(new InProgressState());
    }
}

/// <summary>
/// Stan reprezentujący zadanie w trakcie realizacji (<see cref="TaskStatus.InProgress"/>).
/// Zezwala przypisanemu członkowi koła na zgłoszenie blokady lub przekazanie zadania do weryfikacji.
/// </summary>
public class InProgressState : TaskState
{
    /// <summary>
    /// Pobiera status <see cref="TaskStatus.InProgress"/>.
    /// </summary>
    public override TaskStatus Status => TaskStatus.InProgress;

    /// <summary>
    /// Zapisuje opis blokady w <see cref="TaskItem.BlockReason"/> i przełącza stan zadania na <see cref="BlockedState"/>.
    /// </summary>
    /// <param name="task">Zadanie, dla którego zgłaszana jest blokada.</param>
    /// <param name="user">Przypisany członek koła zgłaszający blokadę.</param>
    /// <param name="reason">Niepusty opis przyczyny blokady.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="reason"/> jest pusty lub zawiera wyłącznie białe znaki.</exception>
    public override void ReportBlock(TaskItem task, User user, string reason)
    {
        EnsureAssignedMember(task, user);

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Opis blokady nie może być pusty.");

        task.BlockReason = reason;
        task.SetState(new BlockedState());
    }

    /// <summary>
    /// Przekazuje zrealizowane zadanie do weryfikacji przez Lidera Projektu, przełączając stan na <see cref="ReviewState"/>.
    /// </summary>
    /// <param name="task">Zadanie zgłaszane do weryfikacji.</param>
    /// <param name="user">Przypisany członek koła zgłaszający zadanie.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    public override void SubmitForReview(TaskItem task, User user)
    {
        EnsureAssignedMember(task, user);
        task.SetState(new ReviewState());
    }
}

/// <summary>
/// Stan reprezentujący zablokowane zadanie oczekujące na decyzję Lidera Projektu (<see cref="TaskStatus.Blocked"/>).
/// Zezwala wyłącznie Liderowi Projektu na odblokowanie zadania.
/// </summary>
public class BlockedState : TaskState
{
    /// <summary>
    /// Pobiera status <see cref="TaskStatus.Blocked"/>.
    /// </summary>
    public override TaskStatus Status => TaskStatus.Blocked;

    /// <summary>
    /// Czyści <see cref="TaskItem.BlockReason"/> i przywraca zadanie do realizacji w stanie <see cref="InProgressState"/>.
    /// </summary>
    /// <param name="task">Zablokowane zadanie do wznowienia.</param>
    /// <param name="user">Lider Projektu podejmujący decyzję o odblokowaniu.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public override void Unblock(TaskItem task, User user)
    {
        EnsureLeader(user);
        task.BlockReason = null;
        task.SetState(new InProgressState());
    }
}

/// <summary>
/// Stan reprezentujący zadanie zgłoszone do weryfikacji (<see cref="TaskStatus.Review"/>).
/// Zezwala wyłącznie Liderowi Projektu na zatwierdzenie zadania lub cofnięcie go do poprawy.
/// </summary>
public class ReviewState : TaskState
{
    /// <summary>
    /// Pobiera status <see cref="TaskStatus.Review"/>.
    /// </summary>
    public override TaskStatus Status => TaskStatus.Review;

    /// <summary>
    /// Zatwierdza wykonanie zadania i przełącza je w końcowy stan <see cref="DoneState"/>.
    /// </summary>
    /// <param name="task">Zadanie podlegające zatwierdzeniu.</param>
    /// <param name="user">Lider Projektu zatwierdzający zadanie.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public override void Approve(TaskItem task, User user)
    {
        EnsureLeader(user);
        task.SetState(new DoneState());
    }

    /// <summary>
    /// Zapisuje opcjonalny komentarz w <see cref="TaskItem.ReviewComment"/> i cofa zadanie do stanu <see cref="InProgressState"/>.
    /// </summary>
    /// <param name="task">Zadanie cofane do poprawy.</param>
    /// <param name="user">Lider Projektu cofający zadanie.</param>
    /// <param name="comment">Opcjonalny komentarz z uwagami do poprawy.</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public override void Reject(TaskItem task, User user, string? comment)
    {
        EnsureLeader(user);
        task.ReviewComment = comment;
        task.SetState(new InProgressState());
    }
}

/// <summary>
/// Stan końcowy reprezentujący zatwierdzone i zakończone zadanie (<see cref="TaskStatus.Done"/>).
/// Nie nadpisuje żadnej operacji przejścia, dzięki czemu trwale blokuje dalsze zmiany statusu.
/// </summary>
public class DoneState : TaskState
{
    /// <summary>
    /// Pobiera status <see cref="TaskStatus.Done"/>.
    /// </summary>
    public override TaskStatus Status => TaskStatus.Done;
    // Brak nadpisań — stan końcowy trwale blokuje dalsze zmiany
}