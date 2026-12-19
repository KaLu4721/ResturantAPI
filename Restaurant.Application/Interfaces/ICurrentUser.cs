namespace Restaurant.Application.Interfaces;

// Ko šalje zahtev. UserId se nikad ne prima iz tela zahteva.
public interface ICurrentUser
{
    string UserId { get; }
    bool IsAdmin { get; }
}
