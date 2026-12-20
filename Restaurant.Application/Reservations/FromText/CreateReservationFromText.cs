using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Reservations.FromText;

public record CreateReservationFromTextCommand(string? Text, string? Mode) : IRequest<ReservationDto>;

public class CreateReservationFromTextCommandValidator : AbstractValidator<CreateReservationFromTextCommand>
{
    public CreateReservationFromTextCommandValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Tekst je obavezan.")
            .MaximumLength(500).WithMessage("Tekst može imati najviše 500 znakova.");

        RuleFor(x => x.Mode)
            .Must(mode => mode is ParserModes.Prompt or ParserModes.Structured)
            .WithMessage($"Parametar mode mora biti '{ParserModes.Prompt}' ili '{ParserModes.Structured}'.");
    }
}

public class CreateReservationFromTextCommandHandler : IRequestHandler<CreateReservationFromTextCommand, ReservationDto>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISender _sender;

    public CreateReservationFromTextCommandHandler(IServiceProvider serviceProvider, ISender sender)
    {
        _serviceProvider = serviceProvider;
        _sender = sender;
    }

    public async Task<ReservationDto> Handle(CreateReservationFromTextCommand request, CancellationToken cancellationToken)
    {
        // Koji parser treba zna se tek iz zahteva, pa ga uzimamo po ključu, a ne kroz konstruktor.
        var parser = _serviceProvider.GetRequiredKeyedService<IReservationParser>(request.Mode);
        var result = await parser.ParseAsync(request.Text!, cancellationToken);

        if (result.Draft is null)
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.Text), "Iz teksta nije moguće izdvojiti podatke o rezervaciji.")]);
        }

        // Ista komanda kao za običan unos: ponovo prolazi ValidationBehavior, pa tek onda handler.
        var command = ReservationDraftMapper.ToCommand(result.Draft);
        return await _sender.Send(command, cancellationToken);
    }
}
