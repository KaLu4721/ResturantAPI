using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurant.Infrastructure.Identity;

namespace Restaurant.Infrastructure.Persistence.Configurations;

// Test korisnik mora da postoji u AspNetUsers zbog stranog ključa Reservation.UserId.
// Nema lozinku, pa ne može da se prijavi. Služi samo TemporaryCurrentUser-u.
public class TestUserConfiguration : IEntityTypeConfiguration<IdentityUser>
{
    public void Configure(EntityTypeBuilder<IdentityUser> builder)
    {
        // Sve vrednosti su fiksne. Da su Guid.NewGuid(), svaka nova migracija bi mislila da se korisnik promenio.
        builder.HasData(new IdentityUser
        {
            Id = TemporaryCurrentUser.TestUserId,
            UserName = "test@restoran.local",
            NormalizedUserName = "TEST@RESTORAN.LOCAL",
            Email = "test@restoran.local",
            NormalizedEmail = "TEST@RESTORAN.LOCAL",
            SecurityStamp = "8f3a1c2e-0000-0000-0000-000000000001",
            ConcurrencyStamp = "8f3a1c2e-0000-0000-0000-000000000002"
        });
    }
}
