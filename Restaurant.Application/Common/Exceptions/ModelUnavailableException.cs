namespace Restaurant.Application.Common.Exceptions;

// Middleware je pretvara u 503. Jezički model ne odgovara (npr. Ollama nije pokrenuta).
public class ModelUnavailableException : Exception
{
    public ModelUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
