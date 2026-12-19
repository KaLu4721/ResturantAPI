using Restaurant.Application.Auth;

namespace Restaurant.Application.Interfaces;

// Application ne zna za Identity ni za JWT, samo za ovaj interfejs.
// Nema CancellationToken jer ga metode UserManager-a ne primaju.
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(string email, string password);
    Task<AuthResponse> LoginAsync(string email, string password);
}
