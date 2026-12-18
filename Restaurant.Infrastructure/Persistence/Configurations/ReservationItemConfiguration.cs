using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence.Configurations;

public class ReservationItemConfiguration : IEntityTypeConfiguration<ReservationItem>
{
    public void Configure(EntityTypeBuilder<ReservationItem> builder)
    {
        // Složeni ključ: isto jelo se u jednoj rezervaciji pojavljuje samo jednom.
        builder.HasKey(ri => new { ri.ReservationId, ri.MenuItemId });

        builder.Property(ri => ri.UnitPrice).HasPrecision(10, 2);

        // Brisanje rezervacije briše i njene stavke.
        builder.HasOne(ri => ri.Reservation)
            .WithMany(r => r.Items)
            .HasForeignKey(ri => ri.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Jelo koje se nalazi u nekoj rezervaciji ne može da se obriše.
        builder.HasOne(ri => ri.MenuItem)
            .WithMany()
            .HasForeignKey(ri => ri.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
