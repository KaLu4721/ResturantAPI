namespace Restaurant.Application.Reservations.FromText;

// Ovo popunjava model. Sva polja su nullable, da bi model mogao da kaže "nije navedeno".
// Datum i vreme su string, da bi mapper sam proverio da li su ispravni.
public record ReservationDraft(
    string? GuestName,
    int? PartySize,
    string? Date,   // yyyy-MM-dd
    string? Time);  // HH:mm

// RawResponse je odgovor modela od reči do reči. Draft je null ako parsiranje nije uspelo.
public record ReservationParseResult(string RawResponse, ReservationDraft? Draft);
