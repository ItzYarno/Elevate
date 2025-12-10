using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Entities
{
    public partial class ElevateContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Locatie> Locaties { get; set; }
        public DbSet<Niveau> Niveaus { get; set; }
        public DbSet<Routes> Routes { get; set; }
        public DbSet<UserLocatie> UserLocaties { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Attempt> Attempts { get; set; }

        private string connectionString = "server=127.0.0.1;port=3306;database=Elevate;user=root;password=root";
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseMySql(
                connectionString,
                new MySqlServerVersion(ServerVersion.AutoDetect(connectionString))
            );
        }
    }
}
