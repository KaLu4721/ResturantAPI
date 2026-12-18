using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public int PartySize { get; set; }

    // Lokalno vreme restorana.
    public DateTime ReservedAt { get; set; }
    public ReservationStatus Status { get; set; }

    public int TableId { get; set; }
    public RestaurantTable Table { get; set; } = null!;

    // Domain ne zna za Identity: čuvamo samo ID korisnika.
    public string UserId { get; set; } = string.Empty;

    public ICollection<ReservationItem> Items { get; set; } = new List<ReservationItem>();
}
