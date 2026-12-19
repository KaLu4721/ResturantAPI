using MediatR;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Reservations;

public record GetReservationsQuery : IRequest<List<ReservationDto>>;

public class GetReservationsQueryHandler : IRequestHandler<GetReservationsQuery, List<ReservationDto>>
{
    private readonly IReservationRepository _reservations;
    private readonly ICurrentUser _currentUser;

    public GetReservationsQueryHandler(IReservationRepository reservations, ICurrentUser currentUser)
    {
        _reservations = reservations;
        _currentUser = currentUser;
    }

    public async Task<List<ReservationDto>> Handle(GetReservationsQuery request, CancellationToken cancellationToken)
    {
        // Admin vidi sve (null = bez filtera), gost samo svoje.
        var userId = _currentUser.IsAdmin ? null : _currentUser.UserId;
        var reservations = await _reservations.GetAllAsync(userId, cancellationToken);

        return reservations.Select(ReservationDto.FromEntity).ToList();
    }
}
