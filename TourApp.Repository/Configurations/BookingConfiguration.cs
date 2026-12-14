using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourApp.Domain.Entities;

namespace TourApp.Repository.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.CustomerName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(b => b.Tour)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b => b.PricePerSeat).HasColumnType("decimal(18,2)");

            builder.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Bookings_SeatCount", "[SeatCount] > 0 AND [SeatCount] <= 1000");
                t.HasCheckConstraint("CK_Bookings_PricePerSeat", "[PricePerSeat] > 0 AND [PricePerSeat] <= 100000");
            });

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }
}
