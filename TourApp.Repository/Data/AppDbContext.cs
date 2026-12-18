using Microsoft.EntityFrameworkCore;
using TourApp.Domain.Entities;

namespace TourApp.Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tour> Tours => Set<Tour>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<User> Users => Set<User>();
        public DbSet<BookingSeatLine> BookingSeatLines => Set<BookingSeatLine>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=ROYAPC\MSSQLSERVER01;Database=TourAppDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
