using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    /// <summary>
    /// Entity Framework Core DbContext for application data.
    /// Contains DbSets for Occupations and Ratings.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<Occupation> Occupations { get; set; }
        public DbSet<OccupationRating> Ratings { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// OnConfiguring is used to configure the context when it is not configured via DI.
        /// In normal app execution the connection is provided via DI in Program.cs.
        /// This provides a fallback so the context can be used in tools or tests that don't use DI.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Load configuration from appsettings.json fallback
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();

                var conn = configuration.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrWhiteSpace(conn))
                {
                    // Use the Pomelo.EntityFrameworkCore.MySql provider. Adjust version to your MySQL server.
                    optionsBuilder.UseMySql(conn, new MySqlServerVersion(new Version(8, 0, 33)));
                }
            }
        }
    }
}