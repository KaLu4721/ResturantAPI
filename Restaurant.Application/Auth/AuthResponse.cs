namespace Restaurant.Application.Auth;

public record AuthResponse(string Token, DateTime ExpiresAtUtc);
