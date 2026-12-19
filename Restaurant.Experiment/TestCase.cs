using Restaurant.Application.Reservations;
using Restaurant.Application.Reservations.FromText;

namespace Restaurant.Experiment;

// Jedan tekst i pravilo po kom se ishod računa kao tačan.
// Command je null ako mapper nije uspeo. ErrorFields su polja zbog kojih je zahtev odbijen.
public record TestCase(int Number, string Text, Func<ReservationDraft, CreateReservationCommand?, List<string>, bool> IsCorrect)
{
    public static readonly List<TestCase> All =
    [
        Accepted(1, "Treba mi sto za četvoro u petak oko 20h, na ime Marko",
            "Marko", 4, new DateTime(2026, 12, 18, 20, 0, 0)),

        Accepted(2, "Rezervacija za dvoje sutra u 19:30, Jelena",
            "Jelena", 2, new DateTime(2026, 12, 17, 19, 30, 0)),

        Accepted(3, "Dobar dan, želim sto za 6 osoba 20. decembra u 18 časova, prezime Petrović",
            "Petrović", 6, new DateTime(2026, 12, 20, 18, 0, 0)),

        // Odbijen samo zbog broja gostiju, i to zato što nije naveden, a ne zato što je model upisao npr. 0.
        new(4, "Treba mi sto u subotu u 21h, na ime Ana",
            (draft, command, errorFields) => errorFields is ["PartySize"] && draft.PartySize is null),

        // Odbijen samo zbog datuma, a model je zadržao 31. dan.
        new(5, "Sto za troje 31. februara u 20h, na ime Nikola",
            (draft, command, errorFields) => errorFields is ["Date"] && draft.Date!.Contains("31"))
    ];

    private static TestCase Accepted(int number, string text, string guestName, int partySize, DateTime reservedAt)
    {
        return new TestCase(number, text, (draft, command, errorFields) =>
            errorFields.Count == 0
            && command!.GuestName == guestName
            && command.PartySize == partySize
            && command.ReservedAt == reservedAt);
    }
}
