using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elevate.Persistentie.Entities
{
    public partial class ElevateContext : DbContext
    {
        public DbSet<ClimbLocation> ClimbLocation { get; set; }
        public DbSet<Grade> Grade { get; set; }
        public DbSet<Routes> Route { get; set; }
        public DbSet<UserLocation> UserLocation { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Project> Project { get; set; }
        public DbSet<Attempt> Attempt { get; set; }

        private string connectionString = "Server=tcp:desendserver.database.windows.net,1433;Initial Catalog=Desend-backend;Persist Security Info=False;User ID=DesendAdmin;Password=Pass123$;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(connectionString);
        }

        public ElevateContext(DbContextOptions<ElevateContext> options)
                : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure cascade delete behavior to avoid cycles
            modelBuilder.Entity<Attempt>()
                .HasOne(a => a.Session)
                .WithMany(s => s.Attempts)
                .HasForeignKey(a => a.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attempt>()
                .HasOne(a => a.Project)
                .WithMany(p => p.Attempts)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ensure UserId is mapped as string (nvarchar(450)) for IdentityServer GUIDs
            modelBuilder.Entity<Project>()
                .Property(p => p.UserId)
                .HasColumnType("nvarchar(450)");

            modelBuilder.Entity<Session>()
                .Property(s => s.UserId)
                .HasColumnType("nvarchar(450)");
        }
    }

    public class ElevateContextFactory : IDesignTimeDbContextFactory<ElevateContext>
    {
        public ElevateContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ElevateContext>();
            optionsBuilder.UseSqlServer("Server=tcp:elevate-db.database.windows.net,1433;Initial Catalog=elevate-BackE;Persist Security Info=False;User ID=elevateAdmin;Password=Pass123$;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
            return new ElevateContext(optionsBuilder.Options);
        }
    }
}
