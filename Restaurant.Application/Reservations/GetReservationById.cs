using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Reservations;

public record GetReservationByIdQuery(int Id) : IRequest<ReservationDto>;

public class GetReservationByIdQueryHandler : IRequestHandler<GetReservationByIdQuery, ReservationDto>
{
    private readonly IReservationRepository _reservations;
    private readonly ICurrentUser _currentUser;

    public GetReservationByIdQueryHandler(IReservationRepository reservations, ICurrentUser currentUser)
    {
        _reservations = reservations;
        _currentUser = currentUser;
    }

    public async Task<ReservationDto> Handle(GetReservationByIdQuery request, CancellationToken cancellationToken)
    {
        var reservation = await _reservations.GetByIdReadOnlyAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Rezervacija sa ID {request.Id} ne postoji.");

        if (!_currentUser.IsAdmin && reservation.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("Možete videti samo svoje rezervacije.");
        }

        return ReservationDto.FromEntity(reservation);
    }
}
