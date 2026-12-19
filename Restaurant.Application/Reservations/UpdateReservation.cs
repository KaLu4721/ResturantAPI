using FluentValidation;
using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Application.Reservations;

// Menjaju se ime, broj gostiju i vreme. Stavke jelovnika se ne menjaju kroz ovu komandu.
public record UpdateReservationCommand(
    int Id,
    string? GuestName,
    int? PartySize,
    DateTime? ReservedAt) : IRequest;

public class UpdateReservationCommandValidator : AbstractValidator<UpdateReservationCommand>
{
    public UpdateReservationCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.GuestName).ValidGuestName();
        RuleFor(x => x.PartySize).ValidPartySize();
        RuleFor(x => x.ReservedAt).ValidReservedAt(timeProvider);
    }
}

public class UpdateReservationCommandHandler : IRequestHandler<UpdateReservationCommand>
{
    private readonly IReservationRepository _reservations;
    private readonly ITableRepository _tables;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateReservationCommandHandler(
        IReservationRepository reservations,
        ITableRepository tables,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _reservations = reservations;
        _tables = tables;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _reservations.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Rezervacija sa ID {request.Id} ne postoji.");

        if (!_currentUser.IsAdmin && reservation.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("Možete menjati samo svoje rezervacije.");
        }

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            throw new ConflictException("Otkazana rezervacija ne može da se menja.");
        }

        var partySize = request.PartySize!.Value;
        var reservedAt = request.ReservedAt!.Value;

        // Sto se bira ponovo, jer su se broj gostiju ili vreme možda promenili.
        // Prosleđujemo Id ove rezervacije da se ne bi sudarila sama sa sobom.
        var table = await _tables.FindFreeTableAsync(partySize, reservedAt, Reservation.Duration, reservation.Id, cancellationToken)
            ?? throw new ConflictException($"Nema slobodnog stola za {partySize} osoba u {reservedAt:dd.MM.yyyy. HH:mm}.");

        reservation.GuestName = request.GuestName!;
        reservation.PartySize = partySize;
        reservation.ReservedAt = reservedAt;
        reservation.TableId = table.Id;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
