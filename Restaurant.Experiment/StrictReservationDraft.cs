namespace Restaurant.Experiment;

// Za dodatni ogled. Ista polja kao ReservationDraft, ali nijedno nije nullable,
// pa šema ne dozvoljava modelu da kaže "nije navedeno".
public record StrictReservationDraft(
    string GuestName,
    int PartySize,
    string Date,
    string Time);
