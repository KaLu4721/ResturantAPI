using Restaurant.Domain.Entities;

namespace Restaurant.Application.Reservations;

public record ReservationItemDto(int MenuItemId, int Quantity, decimal UnitPrice);

public record ReservationDto(
    int Id,
    string GuestName,
    int PartySize,
    DateTime ReservedAt,
    string Status,
    int TableId,
    List<ReservationItemDto> Items)
{
    public static ReservationDto FromEntity(Reservation reservation)
    {
        return new ReservationDto(
            reservation.Id,
            reservation.GuestName,
            reservation.PartySize,
            reservation.ReservedAt,
            reservation.Status.ToString(),
            reservation.TableId,
            reservation.Items
                .Select(i => new ReservationItemDto(i.MenuItemId, i.Quantity, i.UnitPrice))
                .ToList());
    }
}
