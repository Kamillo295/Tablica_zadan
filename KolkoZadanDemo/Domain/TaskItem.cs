using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Domain.States;
using KolkoZadan.Models;

namespace KolkoZadan.Domain;

/// <summary>
/// Reprezentuje pojedyncze zadanie na tablicy koła naukowego.
/// Pełni rolę kontekstu we wzorcu projektowym Stan (State), delegując operacje zmiany statusu do bieżącego obiektu <see cref="TaskState"/>.
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Pobiera unikalny identyfikator zadania.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Pobiera tytuł zadania.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Pobiera szczegółowy opis zadania.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Pobiera nazwę członka koła przypisanego do realizacji zadania.
    /// </summary>
    public string Assignee { get; }

    /// <summary>
    /// Pobiera opis przyczyny blokady zadania, gdy znajduje się ono w statusie <see cref="TaskStatus.Blocked"/>, lub <see langword="null"/>, jeśli zadanie nie jest zablokowane.
    /// </summary>
    public string? BlockReason { get; internal set; }

    /// <summary>
    /// Pobiera opcjonalny komentarz z weryfikacji dodany przez Lidera Projektu przy cofnięciu zadania do poprawy.
    /// </summary>
    public string? ReviewComment { get; internal set; }

    private TaskState _state;

    /// <summary>
    /// Pobiera aktualny status zadania wynikający z jego bieżącego stanu.
    /// </summary>
    public TaskStatus Status => _state.Status;

    /// <summary>
    /// Tworzy nowe zadanie w statusie początkowym <see cref="TaskStatus.ToDo"/>.
    /// </summary>
    /// <param name="id">Identyfikator zadania.</param>
    /// <param name="title">Niepusty tytuł zadania.</param>
    /// <param name="description">Opis zadania.</param>
    /// <param name="assignee">Niepusta nazwa przypisanego wykonawcy.</param>
    /// <param name="createdBy">Użytkownik tworzący zadanie (wymagana rola <see cref="UserRole.ProjectLeader"/>).</param>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="createdBy"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="title"/> lub <paramref name="assignee"/> są puste lub zawierają wyłącznie białe znaki.</exception>
    public TaskItem(int id, string title, string description, string assignee, User createdBy)
    {
        if (createdBy.Role != UserRole.ProjectLeader)
            throw new UnauthorizedAccessException("Tylko Lider Projektu może tworzyć zadania.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tytuł zadania nie może być pusty.");

        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Wykonawca musi zostać przypisany.");

        Id = id;
        Title = title;
        Description = description;
        Assignee = assignee;
        _state = new ToDoState();
    }

    internal void SetState(TaskState newState)
    {
        _state = newState;
    }

    // Delegacja operacji do aktualnego stanu

    /// <summary>
    /// Podejmuje zadanie do realizacji, zmieniając jego status z <see cref="TaskStatus.ToDo"/> na <see cref="TaskStatus.InProgress"/>.
    /// </summary>
    /// <param name="user">Użytkownik podejmujący zadanie (wymagany przypisany <see cref="UserRole.ClubMember"/>).</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na jego podjęcie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    public void Start(User user) => _state.Start(this, user);

    /// <summary>
    /// Zgłasza blokadę w trakcie realizacji zadania, zmieniając jego status z <see cref="TaskStatus.InProgress"/> na <see cref="TaskStatus.Blocked"/>.
    /// </summary>
    /// <param name="user">Użytkownik zgłaszający blokadę (wymagany przypisany <see cref="UserRole.ClubMember"/>).</param>
    /// <param name="reason">Niepusty opis przyczyny blokady lub brakujących zasobów.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na zgłoszenie blokady.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="reason"/> jest pusty lub zawiera wyłącznie białe znaki.</exception>
    public void ReportBlock(User user, string reason) => _state.ReportBlock(this, user, reason);

    /// <summary>
    /// Odblokowuje zadanie po analizie problemu, przywracając jego status z <see cref="TaskStatus.Blocked"/> na <see cref="TaskStatus.InProgress"/> i czyszcząc <see cref="BlockReason"/>.
    /// </summary>
    /// <param name="user">Użytkownik odblokowujący zadanie (wymagana rola <see cref="UserRole.ProjectLeader"/>).</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na odblokowanie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public void Unblock(User user) => _state.Unblock(this, user);

    /// <summary>
    /// Zgłasza realizowane zadanie do weryfikacji, zmieniając jego status z <see cref="TaskStatus.InProgress"/> na <see cref="TaskStatus.Review"/>.
    /// </summary>
    /// <param name="user">Użytkownik zgłaszający zadanie do weryfikacji (wymagany przypisany <see cref="UserRole.ClubMember"/>).</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na zgłoszenie do weryfikacji.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie jest przypisanym członkiem koła.</exception>
    public void SubmitForReview(User user) => _state.SubmitForReview(this, user);

    /// <summary>
    /// Zatwierdza zweryfikowane zadanie, zmieniając jego status z <see cref="TaskStatus.Review"/> na końcowy <see cref="TaskStatus.Done"/>.
    /// </summary>
    /// <param name="user">Użytkownik zatwierdzający zadanie (wymagana rola <see cref="UserRole.ProjectLeader"/>).</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na zatwierdzenie.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public void Approve(User user) => _state.Approve(this, user);

    /// <summary>
    /// Cofa zadanie z weryfikacji do poprawy, zmieniając jego status z <see cref="TaskStatus.Review"/> na <see cref="TaskStatus.InProgress"/> i zapisując opcjonalny komentarz w <see cref="ReviewComment"/>.
    /// </summary>
    /// <param name="user">Użytkownik cofający zadanie do poprawy (wymagana rola <see cref="UserRole.ProjectLeader"/>).</param>
    /// <param name="comment">Opcjonalny komentarz opisujący wymagane poprawki.</param>
    /// <exception cref="InvalidOperationException">Rzucany, gdy bieżący status zadania nie pozwala na cofnięcie do poprawy.</exception>
    /// <exception cref="UnauthorizedAccessException">Rzucany, gdy <paramref name="user"/> nie posiada roli <see cref="UserRole.ProjectLeader"/>.</exception>
    public void Reject(User user, string? comment = null) => _state.Reject(this, user, comment);
}