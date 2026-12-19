using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourApp.Domain.Entities;

namespace TourApp.Repository.Configurations
{
    public class TourConfiguration : IEntityTypeConfiguration<Tour>
    {
        public void Configure(EntityTypeBuilder<Tour> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Destination).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Price).HasColumnType("decimal(18,2)");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Tours_Price", "[Price] > 0 AND [Price] <= 100000");
                t.HasCheckConstraint("CK_Tours_Capacity", "[Capacity] > 0 AND [Capacity] <= 1000");
            });
            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
