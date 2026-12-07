using KolkoZadan.Domain;
using KolkoZadan.Models;

var lider = new User("Anna", UserRole.ProjectLeader);
var czlonek = new User("Jan", UserRole.ClubMember);
var innyCzlonek = new User("Piotr", UserRole.ClubMember);

Console.WriteLine("=== DEMO WZORCA STAN (Kółko Zadań) ===\n");

// 1. Utworzenie zadania przez Lidera -> ToDo
var task = new TaskItem(1, "Polutować czujniki linii", "Płytka pod mini-sumo", czlonek.Name, lider);
Console.WriteLine($"[UTWORZONO] Status: {task.Status}");

// Próba błędna: Lider próbuje podjąć zadanie za wykonawcę
TryAction("Lider próbuje podjąć zadanie", () => task.Start(lider));

// Próba błędna: inny członek próbuje podjąć cudze zadanie
TryAction("Inny członek próbuje podjąć zadanie", () => task.Start(innyCzlonek));

// 2. Podjęcie zadania -> InProgress
task.Start(czlonek);
Console.WriteLine($"[PODJĘTO] Status: {task.Status}");

// 3. Zgłoszenie blokady -> Blocked
task.ReportBlock(czlonek, "Brak rezystorów 10k Ohm w magazynie");
Console.WriteLine($"[ZABLOKOWANO] Status: {task.Status} | Powód: {task.BlockReason}");

// Próba błędna: Członek próbuje sam odblokować zadanie
TryAction("Członek próbuje odblokować", () => task.Unblock(czlonek));

// 4. Odblokowanie przez Lidera -> InProgress
task.Unblock(lider);
Console.WriteLine($"[ODBLOKOWANO] Status: {task.Status}");

// 5. Zgłoszenie do weryfikacji -> Review
task.SubmitForReview(czlonek);
Console.WriteLine($"[DO WERYFIKACJI] Status: {task.Status}");

// 6. Cofnięcie do poprawy przez Lidera -> InProgress
task.Reject(lider, "Zimny lut na czujniku nr 3");
Console.WriteLine($"[COFNIĘTO] Status: {task.Status} | Komentarz: {task.ReviewComment}");

// 7. Ponowne zgłoszenie i zatwierdzenie -> Review -> Done
task.SubmitForReview(czlonek);
task.Approve(lider);
Console.WriteLine($"[ZATWIERDZONO] Status: {task.Status}");

// 8. Próba modyfikacji zakończonego zadania
TryAction("Próba cofnięcia zadania w stanie Done", () => task.Reject(lider, "Jednak nie"));
TryAction("Próba zablokowania zadania w stanie Done", () => task.ReportBlock(czlonek, "Problem"));

static void TryAction(string label, Action action)
{
    try
    {
        action();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ZABLOKOWANA AKCJA] {label} -> {ex.Message}");
    }
}