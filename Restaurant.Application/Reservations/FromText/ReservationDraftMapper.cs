using System.Globalization;
using FluentValidation;
using FluentValidation.Results;

namespace Restaurant.Application.Reservations.FromText;

// Prevodi ono što je model vratio u običnu komandu. Ništa ne popravlja i ne dopunjuje.
public static class ReservationDraftMapper
{
    public static CreateReservationCommand ToCommand(ReservationDraft draft)
    {
        var failures = new List<ValidationFailure>();
        DateOnly? date = null;
        TimeOnly? time = null;

        // null znači da podatak nije naveden, i to hvata validator.
        // Ako je nešto upisano, mora tačno da odgovara formatu.
        if (draft.Date is not null)
        {
            if (DateOnly.TryParseExact(draft.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                date = parsedDate;
            }
            else
            {
                failures.Add(new ValidationFailure(nameof(draft.Date), $"Datum '{draft.Date}' nije ispravan."));
            }
        }

        if (draft.Time is not null)
        {
            if (TimeOnly.TryParseExact(draft.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTime))
            {
                time = parsedTime;
            }
            else
            {
                failures.Add(new ValidationFailure(nameof(draft.Time), $"Vreme '{draft.Time}' nije ispravno."));
            }
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        // Bez datuma ili bez vremena nema ni ReservedAt. Validator zatim javlja da je obavezan.
        DateTime? reservedAt = date is not null && time is not null
            ? date.Value.ToDateTime(time.Value)
            : null;

        return new CreateReservationCommand(draft.GuestName, draft.PartySize, reservedAt, Items: null);
    }
}
