namespace Restaurant.Domain.Entities;

// Vezna tabela za M:N Reservation <-> MenuItem, sa dodatnim podacima.
public class ReservationItem
{
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;

    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; }

    // Cena u trenutku rezervacije, da kasnija promena jelovnika ne menja staru rezervaciju.
    public decimal UnitPrice { get; set; }
}
