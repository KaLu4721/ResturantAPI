namespace Restaurant.Application.Common.Exceptions;

// Middleware je pretvara u 404.
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}
