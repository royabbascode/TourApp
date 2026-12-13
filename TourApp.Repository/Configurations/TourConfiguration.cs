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
            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
