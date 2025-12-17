using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Entities
{
    public partial class ElevateContext : DbContext
    {
        public DbSet<User> User { get; set; }
        public DbSet<ClimbLocation> ClimbLocation { get; set; }
        public DbSet<Grade> Grade { get; set; }
        public DbSet<Routes> Route { get; set; }
        public DbSet<UserLocation> UserLocation { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Project> Project { get; set; }
        public DbSet<Attempt> Attempt { get; set; }

        private string connectionString = "server=127.0.0.1;port=3306;database=Elevate;user=root;password=root";
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseMySql(
                connectionString,
                new MySqlServerVersion(ServerVersion.AutoDetect(connectionString))
            );
        }
        
        public ElevateContext(DbContextOptions<ElevateContext> options)
                : base(options)
        {
        }
    }
}
