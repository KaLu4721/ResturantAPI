using Restaurant.Application.Interfaces;

namespace Restaurant.Infrastructure.Identity;

// PRIVREMENO, samo za korak 3: dok nema prijave, svaki zahtev "šalje" test korisnik.
// U koraku 4 ga menja pravi ICurrentUser koji čita podatke iz JWT tokena.
public class TemporaryCurrentUser : ICurrentUser
{
    public const string TestUserId = "11111111-1111-1111-1111-111111111111";

    public string UserId => TestUserId;
    public bool IsAdmin => false;
}
