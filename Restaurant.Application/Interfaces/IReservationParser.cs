using Restaurant.Application.Reservations.FromText;

namespace Restaurant.Application.Interfaces;

// Pretvara slobodan tekst u ReservationDraft. Application ne zna koji model stoji iza toga.
public interface IReservationParser
{
    Task<ReservationParseResult> ParseAsync(string text, CancellationToken cancellationToken);
}
