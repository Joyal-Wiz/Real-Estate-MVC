using Microsoft.EntityFrameworkCore;
using Real_Estate.Models;

namespace RealEstate.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<PropertyListing> PropertyListings { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        public DbSet<PropertyImage> PropertyImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PropertyListing>()
                .Property(p => p.RentPerMonth)
                .HasPrecision(18, 2);


            modelBuilder.Entity<PropertyListing>()
                .HasOne(p => p.Owner)
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.PropertyListing)
                .WithMany()
                .HasForeignKey(b => b.PropertyListingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Renter)
                .WithMany()
                .HasForeignKey(b => b.RenterId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}