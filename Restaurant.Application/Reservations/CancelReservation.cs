using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Enums;

namespace Restaurant.Application.Reservations;

public record CancelReservationCommand(int Id) : IRequest;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly IReservationRepository _reservations;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public CancelReservationCommandHandler(
        IReservationRepository reservations,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _reservations = reservations;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _reservations.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Rezervacija sa ID {request.Id} ne postoji.");

        if (!_currentUser.IsAdmin && reservation.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("Možete otkazati samo svoje rezervacije.");
        }

        // Ne brišemo red iz baze: otkazana rezervacija ostaje zabeležena, samo oslobađa sto.
        reservation.Status = ReservationStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
