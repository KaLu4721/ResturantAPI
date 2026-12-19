namespace Restaurant.Application.Common.Exceptions;

// Middleware je pretvara u 409. Zahtev je ispravan, ali se kosi sa trenutnim stanjem
// (nema slobodnog stola, broj stola je zauzet, sto ima rezervacije...).
public class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
