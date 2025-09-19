using CineTrackSystem.Models;
using Microsoft.EntityFrameworkCore;
using RentalManagement.Models;

namespace CineTrackSystem.Data

{

    public class AppDbContext : DbContext

    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ActionLog> ActionLogs { get; set; }

        public DbSet<Movie> Movies { get; set; }   

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

           

            modelBuilder.Entity<ActionLog>()

                .HasKey(a => a.ActionID);

            modelBuilder.Entity<ActionLog>()

                .Property(a => a.ActionID)

                .ValueGeneratedOnAdd();

            modelBuilder.Entity<ActionLog>()

                .Property(a => a.ActionDate)

                .HasDefaultValueSql("GETDATE()");

            

            modelBuilder.Entity<Movie>()

                .Property(m => m.BluRayCost)

                .HasPrecision(10, 2);

            base.OnModelCreating(modelBuilder);

        }

    }

}
