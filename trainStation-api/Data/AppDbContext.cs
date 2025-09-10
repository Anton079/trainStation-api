using Microsoft.EntityFrameworkCore;
using trainStation_api.Locations.Models;
using trainStation_api.Tickets.Models;
using trainStation_api.Trains.Models;
using trainStation_api.Users.Models;

namespace trainStation_api.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<Location> Locations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Tickets)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //ticket-train
            modelBuilder.Entity<Train>()
                .HasMany(tr => tr.Tickets)
                .WithOne(t => t.Train)
                .HasForeignKey(t => t.TrainId)
                .OnDelete(DeleteBehavior.Cascade);


            //train -> location (departure)
            modelBuilder.Entity<Train>()
                .HasOne(tr => tr.DepartureLocation)
                .WithMany()
                .HasForeignKey(tr => tr.ArrivalLocationId)
                .OnDelete(DeleteBehavior.Cascade);

            //train -> location (arrival)
            modelBuilder.Entity<Train>()
                .HasOne(tr => tr.DepartureLocation)
                .WithMany()
                .HasForeignKey(tr=> tr.DepartureLocationId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
