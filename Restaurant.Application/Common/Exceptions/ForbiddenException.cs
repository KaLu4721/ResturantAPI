namespace Restaurant.Application.Common.Exceptions;

// Middleware je pretvara u 403. Korisnik je poznat, ali resurs nije njegov.
public class ForbiddenException : Exception
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}
