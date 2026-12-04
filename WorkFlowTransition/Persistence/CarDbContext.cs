using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WorkFlowTransition.Domain.Entities;
using WorkFlowTransition.Models;

namespace WorkFlowTransition.Persistence
{
    public class CarDbContext : DbContext
    {
        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();

        public DbSet<CarAudit> CarAudits => Set<CarAudit>();

        protected override void OnModelCreating(
        ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.CarNumber)
                .IsUnique();

                entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(40);

                entity.Property(x => x.Version)
                .IsConcurrencyToken();

                entity.Property(x => x.DueDate)
                .HasColumnType("date");
            });

            modelBuilder.Entity<CarAudit>()
            .HasKey(x => x.Id);
        }
    }
}
