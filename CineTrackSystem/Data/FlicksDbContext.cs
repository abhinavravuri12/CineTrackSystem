using Microsoft.EntityFrameworkCore;
using RentalManagement.Models;
using System;

namespace RentalManagement.Data
{
    public class FlicksDbContext : DbContext
    {
        public FlicksDbContext(DbContextOptions<FlicksDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            modelBuilder.Entity<Movie>().ToTable("Movies").HasKey(m => m.MovieID);
            modelBuilder.Entity<Person>().ToTable("Persons").HasKey(p => p.UserID);
            modelBuilder.Entity<Rental>().ToTable("Rentals").HasKey(r => r.RentalID);

            
            modelBuilder.Entity<Movie>().Metadata.SetIsTableExcludedFromMigrations(true);
            modelBuilder.Entity<Person>().Metadata.SetIsTableExcludedFromMigrations(true);
            modelBuilder.Entity<Rental>().Metadata.SetIsTableExcludedFromMigrations(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
