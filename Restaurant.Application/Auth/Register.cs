using FluentValidation;
using MediatR;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Auth;

// Uloga namerno nije deo komande: registracija uvek daje ulogu Guest.
public record RegisterCommand(string Email, string Password) : IRequest<AuthResponse>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email je obavezan.")
            .EmailAddress().WithMessage("Email nije ispravan.")
            .MaximumLength(256).WithMessage("Email može imati najviše 256 znakova.");

        // Jačinu lozinke proverava Identity.
        RuleFor(x => x.Password).NotEmpty().WithMessage("Lozinka je obavezna.");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    public RegisterCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return _authService.RegisterAsync(request.Email, request.Password);
    }
}
