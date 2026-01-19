using Housekeepers.Models;
using Microsoft.EntityFrameworkCore;

namespace Housekeepers.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Housekeeper> Housekeepers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Housekeeper>(entity =>
            {
                entity.ToTable("Housekeepers");

                entity.HasKey(h => h.HousekeeperID);

                entity.Property(h => h.HousekeeperID)
                    .ValueGeneratedOnAdd(); 

                entity.Property(h => h.FullName)
                    .IsRequired() 
                    .HasMaxLength(100); 

                entity.Property(h => h.Age)
                    .IsRequired(); 

                entity.Property(h => h.Gender)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(h => h.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(h => h.OnWhatsApp)
                    .IsRequired()
                    .HasDefaultValue(false); 

                entity.Property(h => h.Location)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(h => h.ServiceType)
                    .IsRequired()
                    .HasMaxLength(100); 

                entity.Property(h => h.IsAvailable)
                    .IsRequired()
                    .HasDefaultValue(true); 

                entity.Property(h => h.Description)
                    .IsRequired()
                    .HasMaxLength(1500);

                entity.Property(h => h.ProfilePhotoUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(h => h.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("datetime('now')"); 

                entity.HasIndex(h => h.Location)
                    .HasDatabaseName("IX_Housekeepers_Location");

                entity.HasIndex(h => h.ServiceType)
                    .HasDatabaseName("IX_Housekeepers_ServiceType");

                entity.HasIndex(h => h.IsAvailable)
                    .HasDatabaseName("IX_Housekeepers_IsAvailable");

                entity.HasIndex(h => new { h.Location, h.ServiceType, h.IsAvailable })
                    .HasDatabaseName("IX_Housekeepers_Search");
            });

        }
    }
}
