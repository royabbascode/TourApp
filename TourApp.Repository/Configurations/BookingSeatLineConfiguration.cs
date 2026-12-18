using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourApp.Domain.Entities;

namespace TourApp.Repository.Configurations
{
    public class BookingSeatLineConfiguration : IEntityTypeConfiguration<BookingSeatLine>
    {
        public void Configure(EntityTypeBuilder<BookingSeatLine> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.PricePerSeat).HasColumnType("decimal(18,2)");

            builder.HasOne(l => l.Booking)
                   .WithMany(b => b.SeatLines)
                   .HasForeignKey(l => l.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_BookingSeatLines_SeatCount", "[SeatCount] > 0 AND [SeatCount] <= 1000");
                t.HasCheckConstraint("CK_BookingSeatLines_PricePerSeat", "[PricePerSeat] > 0 AND [PricePerSeat] <= 100000");
            });

            builder.HasQueryFilter(l => !l.Booking.IsDeleted);
        }
    }
}
