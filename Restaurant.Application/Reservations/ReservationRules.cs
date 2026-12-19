using FluentValidation;

namespace Restaurant.Application.Reservations;

// Pravila za polja rezervacije, na jednom mestu.
// Koriste ih validatori za kreiranje i za izmenu rezervacije.
public static class ReservationRules
{
    public static readonly TimeSpan EarliestStart = new(12, 0, 0);
    public static readonly TimeSpan LatestStart = new(22, 0, 0);

    public static IRuleBuilderOptions<T, string?> ValidGuestName<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .NotEmpty().WithMessage("Ime gosta je obavezno.")
            .MaximumLength(100).WithMessage("Ime gosta može imati najviše 100 znakova.");
    }

    public static IRuleBuilderOptions<T, int?> ValidPartySize<T>(this IRuleBuilder<T, int?> rule)
    {
        return rule
            .NotNull().WithMessage("Broj gostiju je obavezan.")
            .InclusiveBetween(1, 12).WithMessage("Broj gostiju mora biti od 1 do 12.");
    }

    public static IRuleBuilderOptions<T, DateTime?> ValidReservedAt<T>(
        this IRuleBuilder<T, DateTime?> rule,
        TimeProvider timeProvider)
    {
        // Must pravila propuštaju null, da bi za prazno polje stigla samo poruka "obavezno".
        return rule
            .NotNull().WithMessage("Datum i vreme rezervacije su obavezni.")
            .Must(reservedAt => reservedAt is null || reservedAt.Value > timeProvider.GetLocalNow().DateTime)
                .WithMessage("Rezervacija mora biti u budućnosti.")
            .Must(reservedAt => reservedAt is null
                    || (reservedAt.Value.TimeOfDay >= EarliestStart && reservedAt.Value.TimeOfDay <= LatestStart))
                .WithMessage("Rezervacija mora početi između 12:00 i 22:00.");
    }
}
