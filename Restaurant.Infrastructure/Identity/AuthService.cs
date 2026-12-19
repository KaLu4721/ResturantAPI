using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Restaurant.Application.Auth;
using Restaurant.Application.Common;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly JwtTokenGenerator _tokenGenerator;

    public AuthService(UserManager<IdentityUser> userManager, JwtTokenGenerator tokenGenerator)
    {
        _userManager = userManager;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResponse> RegisterAsync(string email, string password)
    {
        if (await _userManager.FindByNameAsync(email) is not null)
        {
            throw new ConflictException("Korisnik sa ovim emailom već postoji.");
        }

        // Email je ujedno i korisničko ime. UserManager hešira lozinku i sam upisuje u bazu.
        var user = new IdentityUser { UserName = email, Email = email };
        ThrowIfFailed(await _userManager.CreateAsync(user, password));
        ThrowIfFailed(await _userManager.AddToRoleAsync(user, Roles.Guest));

        return _tokenGenerator.Generate(user, [Roles.Guest]);
    }

    public async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByNameAsync(email);

        // Ista poruka u oba slučaja, da se ne otkriva da li email postoji.
        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
        {
            throw new UnauthorizedException("Pogrešan email ili lozinka.");
        }

        return _tokenGenerator.Generate(user, await _userManager.GetRolesAsync(user));
    }

    // Identity ne baca izuzetak nego vraća listu grešaka (npr. slaba lozinka). Od nje pravimo 400.
    private static void ThrowIfFailed(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new ValidationException(result.Errors.Select(e => new ValidationFailure(
                e.Code.StartsWith("Password") ? "Password" : "Email",
                e.Description)));
        }
    }
}
