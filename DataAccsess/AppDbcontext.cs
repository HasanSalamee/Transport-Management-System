// Data/ApplicationDbContext.cs
using DataAccsess;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace DataAccsess
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Stop> Stops { get; set; }
        public DbSet<Line> Lines { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<LinePassenger> LinePassengers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Line>(entity =>
            {
                entity.HasKey(e => e.LineId);
                entity.ToTable("lines");

                entity.HasOne(e => e.Bus)
                      .WithOne(b => b.Line)
                      .HasForeignKey<Line>(e => e.BusId)
                      .OnDelete(DeleteBehavior.Cascade);

            });
            modelBuilder.Entity<Bus>(entity =>
            {
                entity.HasKey(e => e.BusId);
                entity.ToTable("Buses");
                 
                entity.HasOne(e => e.Line)
                      .WithOne(l => l.Bus)
                      .HasForeignKey<Line>(l => l.BusId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LinePassenger>(entity =>
            {
                entity.HasKey(e => e.LinePassengersId);
                entity.ToTable("LinePassengers");
                
                entity.HasOne(e => e.Line)
                      .WithMany(l => l.LinePassengers)
                      .HasForeignKey(e => e.LineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Stop>(entity =>
            {
                entity.HasKey(e => e.StopId);
                entity.ToTable("Stops");
                entity.HasOne(e => e.Line)
                      .WithMany(l => l.Stops)
                      .HasForeignKey(e => e.LineId)
                      .OnDelete(DeleteBehavior.Cascade);
                


            });

        }

    }
}