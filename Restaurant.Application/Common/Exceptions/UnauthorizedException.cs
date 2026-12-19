namespace Restaurant.Application.Common.Exceptions;

// Middleware je pretvara u 401. Ne znamo ko je korisnik (npr. pogrešna lozinka).
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
