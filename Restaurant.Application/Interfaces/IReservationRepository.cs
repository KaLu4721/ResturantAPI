using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces;

public interface IReservationRepository
{
    // Za komande: rezervacija sa stavkama, entitet se prati.
    Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Za upite: AsNoTracking, sa stavkama.
    Task<Reservation?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken);

    // userId == null: sve rezervacije (admin). Inače samo rezervacije tog korisnika.
    Task<List<Reservation>> GetAllAsync(string? userId, CancellationToken cancellationToken);

    // Nema Remove: rezervacija se ne briše, nego joj se Status menja u Cancelled.
    void Add(Reservation reservation);
}
