namespace Restaurant.Domain.Entities;

public class RestaurantTable
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Seats { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
